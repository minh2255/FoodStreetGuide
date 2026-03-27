using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using MobileApp.Core.Interfaces;
using MobileApp.Services;
using MobileApp.Views;

namespace MobileApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ITtsService, DeviceTtsService>();
        builder.Services.AddSingleton<IAudioQueueService, AudioQueueService>();
        builder.Services.AddSingleton<IAudioCacheService, AudioCacheService>();
        builder.Services.AddTransient<MapPage>();

        return builder.Build();
    }
}