using System.Net.Http.Json;
using MobileApp.Core.Interfaces;

namespace MobileApp.Services;

public class RemoteTtsService : ITtsService
{
    private readonly HttpClient _http;
    private readonly string _baseUrl = "http://10.0.2.2:5000";

    public RemoteTtsService()
    {
        _http = new HttpClient();
    }

    public async Task<string?> GetAudioUrlAsync(string poiId, string text, string language = "vi")
    {
        try
        {
            var request = new { poiId, text, language };
            var response = await _http.PostAsJsonAsync(
                $"{_baseUrl}/api/Tts/generate", request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content
                    .ReadFromJsonAsync<TtsResponse>();
                return result?.AudioUrl;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"TTS Error: {ex.Message}");
        }
        return null;
    }
}

public record TtsResponse(string AudioUrl, string PoiId);