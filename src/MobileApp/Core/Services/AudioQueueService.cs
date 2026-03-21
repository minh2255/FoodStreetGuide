using MobileApp.Core.Interfaces;

namespace MobileApp.Services;

public class AudioQueueService : IAudioQueueService
{
    private readonly SemaphoreSlim _lock = new(1, 1);
    private string? _lastPoiId;
    private DateTime _lastPlayedAt = DateTime.MinValue;
    private readonly TimeSpan _cooldown = TimeSpan.FromSeconds(3);

    public async Task PlayAsync(string poiID, Func<Task> playAction)
    {
        await _lock.WaitAsync();
        try
        {
            if (_lastPoiID == poiID &&
                DateTime.Now - _lastPlayedAt < _cooldown)
                return;

            _lastPoiID = poiID;
            _lastPlayedAt = DateTime.Now;
        }
        finally
        {
            _lock.Release();
        }

        await playAction();
    }
}