namespace MobileApp.Core.Interfaces;

public interface IAudioQueueService
{
    Task PlayAsync(string poiID, Func<Task> playAction);
}
