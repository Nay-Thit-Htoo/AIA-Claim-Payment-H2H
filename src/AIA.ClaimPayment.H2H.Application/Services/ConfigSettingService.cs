using AIA.ClaimPayment.H2H.Domain.Entities;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Repository;

namespace AIA.ClaimPayment.H2H.Application.Services;

public class ConfigSettingService : IConfigSettingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly Dictionary<string, string> _cache = new(StringComparer.OrdinalIgnoreCase);

    public ConfigSettingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public string GetValue(string key)
    {
        if (_cache.TryGetValue(key, out var value))
        {
            return value;
        }

        // Load from database
        var settings = _unitOfWork.ConfigSettings.GetAllAsync().Result.ToList();
        foreach (var s in settings)
        {
            if (!_cache.ContainsKey(s.Key))
            {
                _cache[s.Key] = s.Value;
            }
        }

        return _cache.TryGetValue(key, out value) ? value : string.Empty;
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

    public async Task SetValueAsync(string key, string value, string name = "")
    {
        var existing = (await _unitOfWork.ConfigSettings.GetAllAsync()).FirstOrDefault(c => c.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            existing.Value = value;
            existing.UpdateDate = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(name)) existing.Name = name;
            await _unitOfWork.ConfigSettings.UpdateAsync(existing);
        }
        else
        {
            await _unitOfWork.ConfigSettings.AddAsync(new ConfigSetting
            {
                Name = string.IsNullOrEmpty(name) ? key : name,
                Key = key,
                Value = value,
                IsActive = true,
                CreatedDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow
            });
        }

        _cache[key] = value;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> ExistsAsync(string key)
    {
        var settings = await _unitOfWork.ConfigSettings.GetAllAsync();
        return settings.Any(c => c.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public async Task ReloadAsync()
    {
        _cache.Clear();
        var settings = await _unitOfWork.ConfigSettings.GetAllAsync();
        foreach (var s in settings)
        {
            _cache[s.Key] = s.Value;
        }
    }
}