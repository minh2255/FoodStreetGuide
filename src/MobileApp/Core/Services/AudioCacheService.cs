using MobileApp.Core.Interfaces;

namespace MobileApp.Services;

public class AudioCacheService : IAudioCacheService
{
    private readonly Dictionary<string, string> _cache = new();

    public Task<string?> GetCachedPathAsync(string poiID, string language)
    {
        var key = $"{poiId}_{language}";
        _cache.TryGetValue(key, out var path);
        return Task.FromResult(path);
    }

    public Task SaveCacheAsync(string poiID, string language, string filePath)
    {
        var key = $"{poiID}_{language}";
        _cache[key] = filePath;
        return Task.CompletedTask;
    }
}
