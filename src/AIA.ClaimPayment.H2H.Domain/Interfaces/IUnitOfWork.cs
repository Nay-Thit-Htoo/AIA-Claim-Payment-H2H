using AIA.ClaimPayment.H2H.Domain.Entities;

namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<ClaimFile> ClaimFiles { get; }
    IRepository<ILClaim> ILClaims { get; }
    IRepository<CRMClaim> CRMClaims { get; }
    IRepository<COASTClaim> COASTClaims { get; }
    IRepository<MatchedReportTransfer> MatchedReportTransfers { get; }
    IRepository<FailedReportAlert> FailedReportAlerts { get; }
    IRepository<ConfigSetting> ConfigSettings { get; }
    Task<int> SaveChangesAsync();
}