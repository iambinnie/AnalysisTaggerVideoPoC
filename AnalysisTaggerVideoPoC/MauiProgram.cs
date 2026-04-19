using LibVLCSharp.MAUI;
using AnalysisTaggerVideoPoC;
using AnalysisTaggerVideoPoC.Pages;
using AnalysisTaggerVideoPoC.ViewModels;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseLibVLCSharp(); // registers the LibVLC handler

        // PoC — simple singleton registrations, no full DI structure yet
        builder.Services.AddSingleton<LibVLCSharp.Shared.LibVLC>(_ => new LibVLCSharp.Shared.LibVLC());
        builder.Services.AddTransient<VideoPoCViewModel>();
        builder.Services.AddTransient<VideoPoCPage>();

        return builder.Build();
    }
}