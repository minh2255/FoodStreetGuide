using MobileApp.Core.Interfaces;

namespace MobileApp.Services;

public class DeviceTtsService : ITtsService
{
    public async Task<string?> GetAudioUrlAsync(string poiID, string text, string language = "vi")
    {
        var settings = new SpeechOptions
        {
            Locale = language == "vi"
                ? CultureInfo.GetCultureInfo("vi-VN")
                : CultureInfo.GetCultureInfo("en-US")
        };

        await TextToSpeech.Default.SpeakAsync(text, settings);
        return null;
    }
}