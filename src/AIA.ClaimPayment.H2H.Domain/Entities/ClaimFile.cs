using AIA.ClaimPayment.H2H.Domain.Enums;

namespace AIA.ClaimPayment.H2H.Domain.Entities;

public class ClaimFile
{
    public int ClaimFileID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public int TotalCount { get; set; }
    public int SuccessCount { get; set; }
    public int RejectCount { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }

    public virtual ICollection<ILClaim> ILClaims { get; set; } = new List<ILClaim>();
    public virtual ICollection<CRMClaim> CRMClaims { get; set; } = new List<CRMClaim>();
    public virtual ICollection<COASTClaim> COASTClaims { get; set; } = new List<COASTClaim>();
}