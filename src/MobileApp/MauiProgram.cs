using MobileApp.Core.Interfaces;
using MobileApp.Services;

namespace MobileApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMaui()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Dùng DeviceTtsService khi dev (không cần server)
        builder.Services.AddSingleton<ITtsService, DeviceTtsService>();
        builder.Services.AddSingleton<IAudioQueueService, AudioQueueService>();
        builder.Services.AddSingleton<IAudioCacheService, AudioCacheService>();
        builder.Services.AddTransient<MapPage>();

        return builder.Build();
    }
}
