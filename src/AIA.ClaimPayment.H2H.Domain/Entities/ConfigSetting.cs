namespace AIA.ClaimPayment.H2H.Domain.Entities;

public class ConfigSetting
{
    public int ID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedDate { get; set; }
    public DateTime UpdateDate { get; set; }
}