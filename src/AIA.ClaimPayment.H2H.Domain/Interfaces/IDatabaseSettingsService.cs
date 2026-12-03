namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IDatabaseSettingsService
{
    string GetValue(string key);
    T GetValue<T>(string key);
    Task ReloadAsync();
}