namespace MobileApp.Core.Interfaces;

public interface IAudioCacheService
{
    Task<string?> GetCachedPathAsync(string poiID, string language);
    Task SaveCacheAsync(string poiID, string language, string filePath);
}