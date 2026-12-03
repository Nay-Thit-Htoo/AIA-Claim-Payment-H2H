using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Repository;

namespace AIA.ClaimPayment.H2H.Infrastructure;

public class DatabaseSettingsProvider : IDatabaseSettingsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly Dictionary<string, string> _cache = new(StringComparer.OrdinalIgnoreCase);
    private bool _loaded = false;

    public DatabaseSettingsProvider(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public string GetValue(string key)
    {
        if (!_loaded)
        {
            throw new InvalidOperationException("Settings not loaded. Call ReloadAsync() first.");
        }

        return _cache.TryGetValue(key, out var value) ? value : string.Empty;
    }

    public T GetValue<T>(string key)
    {
        var value = GetValue(key);
        if (string.IsNullOrEmpty(value))
        {
            return default!;
        }

        try
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch
        {
            return default!;
        }
    }

    public async Task ReloadAsync()
    {
        _cache.Clear();
        var settings = await _unitOfWork.ConfigSettings.GetAllAsync();
        foreach (var s in settings)
        {
            if (s.IsActive)
            {
                _cache[s.Key] = s.Value;
            }
        }
        _loaded = true;
    }
}