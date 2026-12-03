using AIA.ClaimPayment.H2H.Domain.Enums;

namespace AIA.ClaimPayment.H2H.Domain.Entities;

public class MatchedReportTransfer
{
    public int ID { get; set; }
    public int? CRM_ID { get; set; }
    public int? COAST_ID { get; set; }
    public int? IL_ID { get; set; }
    public string ReportMessageID { get; set; } = string.Empty;
    public string ReportName { get; set; } = string.Empty;
    public DateTime ValueDate { get; set; }
    public string PaymentType { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string ExchangeMethod { get; set; } = string.Empty;
    public string PurposeOfRemittance { get; set; } = string.Empty;
    public string BeneficiaryAccountNo { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public string BeneficiaryAddress { get; set; } = string.Empty;
    public string BeneficiaryCity { get; set; } = string.Empty;
    public string BeneficiaryCountry { get; set; } = string.Empty;
    public string BeneficiaryBankName { get; set; } = string.Empty;
    public string BranchNameAddress { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string SettlementAccountNo { get; set; } = string.Empty;
    public decimal BankCharges { get; set; }
    public string ChargesAccountNo { get; set; } = string.Empty;
    public string InformationToRemittanceBank { get; set; } = string.Empty;
    public string MessageToBeneficiary { get; set; } = string.Empty;
    public string BeneficiaryEmailAddress1 { get; set; } = string.Empty;
    public string BeneficiaryEmailAddress2 { get; set; } = string.Empty;
    public string Contents { get; set; } = string.Empty;
    public string CustomerReference { get; set; } = string.Empty;
    public string Request { get; set; } = string.Empty;
    public string Response { get; set; } = string.Empty;
    public int RetryCount { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Pending;
    public DateTime CreatedDate { get; set; }

    public virtual CRMClaim? CRM { get; set; }
    public virtual COASTClaim? COAST { get; set; }
    public virtual ILClaim? IL { get; set; }
}