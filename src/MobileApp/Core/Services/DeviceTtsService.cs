using MobileApp.Core.Interfaces;

namespace MobileApp.Services;

public class DeviceTtsService : ITtsService
{
    public async Task<string?> GetAudioUrlAsync(string poiId, string text, string language = "vi")
    {
        var locales = await TextToSpeech.Default.GetLocalesAsync();
        var locale = locales.FirstOrDefault(l => l.Language.StartsWith(language));

        var settings = new SpeechOptions
        {
            Locale = locale
        };

        await TextToSpeech.Default.SpeakAsync(text, settings);
        return null;
    }
}
