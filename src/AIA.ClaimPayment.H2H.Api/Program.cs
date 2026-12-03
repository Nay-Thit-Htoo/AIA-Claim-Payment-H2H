using AIA.ClaimPayment.H2H.Application.Services;
using AIA.ClaimPayment.H2H.Application.Validators;
using AIA.ClaimPayment.H2H.Api.Middleware;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Infrastructure;
using AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;
using AIA.ClaimPayment.H2H.Infrastructure.Hangfire;
using AIA.ClaimPayment.H2H.Infrastructure.Policies;
using AIA.ClaimPayment.H2H.Repository;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using AIA.ClaimPayment.H2H.Application.Mappings;

var builder = WebApplication.CreateBuilder(args);

// Serilog configuration
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/api-log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "AIA Claim Payment H2H API",
        Version = "v1",
        Description = "Claims Processing API with IL, CRM, COAST matching, SFTP transfer, and email alerts"
    });
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer {token}'"
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// JWT Authentication
var jwtSecret = builder.Configuration["Auth:JwtSecretKey"] ?? "DefaultSecretKey12345678901234567890";
var key = Encoding.ASCII.GetBytes(jwtSecret);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// Application services
builder.Services.AddScoped<IClaimFileService, ClaimFileService>();
builder.Services.AddScoped<IClaimMatchingService, ClaimMatchingService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Infrastructure services
builder.Services.AddScoped<IDatabaseSettingsService, DatabaseSettingsProvider>();
builder.Services.AddRetryPolicies();

// AutoMapper
builder.Services.AddAutoMapper(cfg => { cfg.AddProfile<MappingProfile>(); });

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

// Repository
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Excel Reader
builder.Services.AddScoped<IExcelReader, ExcelReader>();

// Config setting service (will be resolved from DatabaseSettingsProvider)
builder.Services.AddScoped<IConfigSettingService>(sp =>
{
    var unitOfWork = sp.GetRequiredService<IUnitOfWork>();
    return new AIA.ClaimPayment.H2H.Application.Services.ConfigSettingService(unitOfWork);
});

// External services - configured from ConfigSetting table (values will be loaded at runtime)
builder.Services.AddSingleton<ISftpService>(sp =>
{
    var config = sp.GetRequiredService<IDatabaseSettingsService>();
    var host = config.GetValue("Sftp:Host") ?? "localhost";
    var port = config.GetValue<int>("Sftp:Port");
    var username = config.GetValue("Sftp:Username") ?? string.Empty;
    var privateKeyPath = config.GetValue("Sftp:PrivateKeyPath") ?? string.Empty;
    var remoteDirectory = config.GetValue("Sftp:RemoteDirectory") ?? "/";
    return new SftpService(host, port, username, privateKeyPath, remoteDirectory);
});

builder.Services.AddSingleton<IPgpService>(sp => new PgpService());
builder.Services.AddSingleton<IEmailService>(sp =>
{
    var config = sp.GetRequiredService<IDatabaseSettingsService>();
    var smtpHost = config.GetValue("Smtp:Host") ?? "localhost";
    var smtpPort = config.GetValue<int>("Smtp:Port");
    var smtpUser = config.GetValue("Smtp:Username") ?? string.Empty;
    var smtpPass = config.GetValue("Smtp:Password") ?? string.Empty;
    var useSsl = config.GetValue<bool>("Smtp:UseSsl");
    return new EmailService(smtpHost, smtpPort, smtpUser, smtpPass, useSsl);
});

var app = builder.Build();

// Configure middleware pipeline
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AIA Claim Payment H2H API v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Initialize database settings on startup
using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbSettings = scope.ServiceProvider.GetRequiredService<IDatabaseSettingsService>();
        dbSettings.ReloadAsync().Wait();
    }
    catch (Exception ex)
    {
        Log.Warning(ex, "Could not load database settings on startup. Settings will be loaded on first request.");
    }
}

app.Run();