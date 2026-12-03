namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IConfigSettingService
{
    string GetValue(string key);
    T GetValue<T>(string key);
    Task SetValueAsync(string key, string value, string name = "");
    Task<bool> ExistsAsync(string key);
    Task ReloadAsync();
}