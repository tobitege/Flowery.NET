using Avalonia;
using Flowery.NET.Photos;
#if FLOWERY_WINDOWS_UPDATES
using Flowery.NET.DesktopUpdates;
#endif
using Flowery.Skia;

namespace Flowery.NET.Photos.Desktop;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var builder = BuildAvaloniaApp();
#if DEBUG
        var enableCdp = args.Contains("--cdp");
        if (enableCdp)
            builder.AfterSetup(_ => Avalonia.Diagnostics.Cdp.CdpServer.Start(9222));
        try
        {
            builder.StartWithClassicDesktopLifetime(args);
        }
        finally
        {
            if (enableCdp) Avalonia.Diagnostics.Cdp.CdpServer.Stop();
        }
#else
        builder.StartWithClassicDesktopLifetime(args);
#endif
    }

    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure(() => new App
        {
#if FLOWERY_WINDOWS_UPDATES
            ShowUpdates = DesktopUpdateWindow.IsSupported
                ? (window, restart) => DesktopUpdateWindow.ShowAsync(window, "Photos", typeof(Program).Assembly, restart)
                : null
#endif
        })
        .UsePlatformDetect().WithSafeInterFont()
        .ConfigureFonts(manager => manager.AddFontCollection(new SafeEmbeddedFontCollection(
            new Uri("fonts:Flowery.NET.Photos"), new Uri(Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts")))))
        .LogToTrace();
}
