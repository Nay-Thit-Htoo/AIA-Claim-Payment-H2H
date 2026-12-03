using AIA.ClaimPayment.H2H.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIA.ClaimPayment.H2H.Repository;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ClaimFile> ClaimFiles { get; set; }
    public DbSet<ILClaim> ILClaims { get; set; }
    public DbSet<CRMClaim> CRMClaims { get; set; }
    public DbSet<COASTClaim> COASTClaims { get; set; }
    public DbSet<MatchedReportTransfer> MatchedReportTransfers { get; set; }
    public DbSet<FailedReportAlert> FailedReportAlerts { get; set; }
    public DbSet<ConfigSetting> ConfigSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ClaimFile
        modelBuilder.Entity<ClaimFile>(entity =>
        {
            entity.HasKey(e => e.ClaimFileID);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Path).IsRequired().HasMaxLength(500);
            entity.Property(e => e.FileType).HasMaxLength(50);
            entity.HasMany(e => e.ILClaims).WithOne(e => e.ClaimFile).HasForeignKey(e => e.ClaimFileID).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.CRMClaims).WithOne(e => e.ClaimFile).HasForeignKey(e => e.ClaimFileID).OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(e => e.COASTClaims).WithOne(e => e.ClaimFile).HasForeignKey(e => e.ClaimFileID).OnDelete(DeleteBehavior.Cascade);
        });

        // ILClaim
        modelBuilder.Entity<ILClaim>(entity =>
        {
            entity.HasKey(e => e.IL_ID);
            entity.Property(e => e.PolicyNo).HasMaxLength(100);
            entity.Property(e => e.PolicyHolderName).HasMaxLength(255);
            entity.Property(e => e.NameOfBank).HasMaxLength(255);
            entity.Property(e => e.NameOfAccountHolder).HasMaxLength(255);
            entity.Property(e => e.AccountNumber).HasMaxLength(100);
            entity.Property(e => e.PaymentRequestedBy).HasMaxLength(255);
            entity.Property(e => e.PaymentApprovedBy).HasMaxLength(255);
            entity.Property(e => e.AuthorisedBy).HasMaxLength(255);
            entity.Property(e => e.PaymentNo).HasMaxLength(100);
            entity.HasIndex(e => new { e.PolicyNo, e.PaymentAmount, e.TransactionDate });
        });

        // CRMClaim
        modelBuilder.Entity<CRMClaim>(entity =>
        {
            entity.HasKey(e => e.CRM_ID);
            entity.Property(e => e.CaseNumber).HasMaxLength(100);
            entity.Property(e => e.Owner).HasMaxLength(255);
            entity.Property(e => e.PolicyHolderName).HasMaxLength(255);
            entity.Property(e => e.GroupMasterPolicy).HasMaxLength(100);
            entity.Property(e => e.PolicyNo).HasMaxLength(100);
            entity.Property(e => e.BankAccountName).HasMaxLength(255);
            entity.Property(e => e.BankAccountNo).HasMaxLength(100);
            entity.Property(e => e.TypeOfBenefit).HasMaxLength(100);
            entity.Property(e => e.TypeOfPayment).HasMaxLength(100);
            entity.Property(e => e.BankName).HasMaxLength(255);
            entity.Property(e => e.Bank).HasMaxLength(255);
            entity.Property(e => e.BancaAgent).HasMaxLength(255);
            entity.Property(e => e.DOAApprover).HasMaxLength(255);
            entity.Property(e => e.DOAAuthorizer).HasMaxLength(255);
            entity.Property(e => e.CaseType).HasMaxLength(100);
            entity.Property(e => e.Channel).HasMaxLength(100);
            entity.Property(e => e.CaseCategory).HasMaxLength(100);
            entity.HasIndex(e => new { e.PolicyNo, e.TotalClaimPayableAmount, e.FinanceDate });
        });

        // COASTClaim
        modelBuilder.Entity<COASTClaim>(entity =>
        {
            entity.HasKey(e => e.COAST_ID);
            entity.Property(e => e.Source).HasMaxLength(100);
            entity.Property(e => e.BatchNo).HasMaxLength(100);
            entity.Property(e => e.VoucherNumber).HasMaxLength(100);
            entity.Property(e => e.DeptCode).HasMaxLength(50);
            entity.Property(e => e.DeskCode).HasMaxLength(50);
            entity.Property(e => e.ACCode).HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.SuspenseNo).HasMaxLength(100);
            entity.Property(e => e.PolicyNo).HasMaxLength(100);
            entity.Property(e => e.Sub).HasMaxLength(100);
            entity.Property(e => e.Office).HasMaxLength(100);
            entity.Property(e => e.ProdCode).HasMaxLength(50);
            entity.Property(e => e.TranCode).HasMaxLength(50);
            entity.Property(e => e.AGYAgentCode).HasMaxLength(50);
            entity.Property(e => e.TY).HasMaxLength(10);
            entity.Property(e => e.CurrCode).HasMaxLength(10);
            entity.Property(e => e.AccountCode).HasMaxLength(50);
            entity.Property(e => e.ClaimPaymentNo).HasMaxLength(100);
            entity.Property(e => e.BizSource).HasMaxLength(100);
            entity.Property(e => e.ReferenceNo).HasMaxLength(100);
            entity.HasIndex(e => new { e.PolicyNo, e.Credit, e.ProdCode, e.TranDate });
        });

        // MatchedReportTransfer
        modelBuilder.Entity<MatchedReportTransfer>(entity =>
        {
            entity.HasKey(e => e.ID);
            entity.Property(e => e.ReportMessageID).IsRequired().HasMaxLength(500);
            entity.HasIndex(e => e.ReportMessageID).IsUnique();
            entity.HasOne(e => e.CRM).WithMany().HasForeignKey(e => e.CRM_ID).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.COAST).WithMany().HasForeignKey(e => e.COAST_ID).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.IL).WithMany().HasForeignKey(e => e.IL_ID).OnDelete(DeleteBehavior.SetNull);
        });

        // FailedReportAlert
        modelBuilder.Entity<FailedReportAlert>(entity =>
        {
            entity.HasKey(e => e.ID);
            entity.Property(e => e.RecipientEmail).HasMaxLength(255);
            entity.Property(e => e.CcEmail).HasMaxLength(255);
            entity.Property(e => e.Subject).HasMaxLength(255);
            entity.HasOne(e => e.CRM).WithMany().HasForeignKey(e => e.CRM_ID).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.COAST).WithMany().HasForeignKey(e => e.COAST_ID).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.IL).WithMany().HasForeignKey(e => e.IL_ID).OnDelete(DeleteBehavior.SetNull);
        });

        // ConfigSetting
        modelBuilder.Entity<ConfigSetting>(entity =>
        {
            entity.HasKey(e => e.ID);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Value).IsRequired();
            entity.HasIndex(e => e.Key).IsUnique();
        });
    }
}