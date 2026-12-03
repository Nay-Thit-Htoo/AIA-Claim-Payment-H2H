using AIA.ClaimPayment.H2H.Domain.Entities;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AIA.ClaimPayment.H2H.Repository;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        ClaimFiles = new GenericRepository<ClaimFile>(_context);
        ILClaims = new GenericRepository<ILClaim>(_context);
        CRMClaims = new GenericRepository<CRMClaim>(_context);
        COASTClaims = new GenericRepository<COASTClaim>(_context);
        MatchedReportTransfers = new GenericRepository<MatchedReportTransfer>(_context);
        FailedReportAlerts = new GenericRepository<FailedReportAlert>(_context);
        ConfigSettings = new GenericRepository<ConfigSetting>(_context);
    }

    public IRepository<ClaimFile> ClaimFiles { get; }
    public IRepository<ILClaim> ILClaims { get; }
    public IRepository<CRMClaim> CRMClaims { get; }
    public IRepository<COASTClaim> COASTClaims { get; }
    public IRepository<MatchedReportTransfer> MatchedReportTransfers { get; }
    public IRepository<FailedReportAlert> FailedReportAlerts { get; }
    public IRepository<ConfigSetting> ConfigSettings { get; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}