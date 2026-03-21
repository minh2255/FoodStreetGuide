namespace MobileApp.Core.Interfaces;

public interface ITtsService {
    Task<string?> GetAudioUrlAsync(string poiID, string text, string language = "vi");
}
