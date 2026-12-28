using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Flowery.Controls;
using Flowery.Localization;
using Flowery.NET.Gallery.Localization;
using Flowery.Skia;

namespace Flowery.NET.Gallery;

public partial class App : Application
{
    public Func<Window, Task>? ShowUpdates { get; init; }

    public override void Initialize()
    {
        // The live glass blur and shader backgrounds come from Flowery.NET.Skia.
        FlowerySkia.Register();
        AvaloniaXamlLoader.Load(this);

        // Force GalleryLocalization static constructor to run early,
        // which registers the CustomResolver with FloweryLocalization
        // so sidebar items display translated text instead of keys.
        _ = GalleryLocalization.Instance;
    }

    /// <summary>
    /// Logs a fatal exception to Debug output and a crash.log file.
    /// </summary>
    internal static void LogFatal(string source, Exception? ex)
    {
        var message = $"[{DateTimeOffset.Now:O}] {source}: {ex}\n";
        Debug.WriteLine(message);
        Console.Error.WriteLine(message);

        try
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Flowery.NET.Gallery");
            Directory.CreateDirectory(dir);
            var logPath = Path.Combine(dir, "crash.log");
            File.AppendAllText(logPath, message);
            Debug.WriteLine($"Crash log written to: {logPath}");
        }
        catch
        {
            // Ignore file IO failures; Debug output is still useful.
        }
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Restore saved app language (if any)
        // GalleryLocalization syncs automatically via FloweryLocalization.CultureChanged
        var savedLanguage = GallerySettings.LoadLanguage();
        if (!string.IsNullOrWhiteSpace(savedLanguage))
            FloweryLocalization.SetCulture(savedLanguage);

        // Save language whenever it changes
        FloweryLocalization.CultureChanged += (_, culture) => GallerySettings.SaveLanguage(culture.Name);

        // Restore saved theme or use Dark as default
        var savedTheme = GallerySettings.Load() ?? "Dark";
        DaisyThemeManager.ApplyTheme(savedTheme);

        // Save theme whenever it changes
        DaisyThemeManager.ThemeChanged += (_, name) => GallerySettings.Save(name);

        // Restore the backdrop chosen in the sidebar; a text an older or newer Gallery saved may not parse.
        try
        {
            DaisyThemeManager.BackdropOverride = GallerySettings.LoadBackdrop();
        }
        catch (FormatException)
        {
            // Forgotten, so that the next start does not try it again.
            GallerySettings.SaveBackdrop(null);
        }
        DaisyThemeManager.BackdropOverrideChanged += (_, _) => GallerySettings.SaveBackdrop(DaisyThemeManager.BackdropOverride);

        // Restore the base color chosen in the sidebar.
        DaisyThemeManager.BaseOverride = GallerySettings.LoadBaseColor();
        DaisyThemeManager.BaseOverrideChanged += (_, _) => GallerySettings.SaveBaseColor(DaisyThemeManager.BaseOverride);

        // Restore saved global size (if any). FlowerySizeManager defaults to Medium.
        var savedGlobalSize = GallerySettings.LoadGlobalSize();
        if (savedGlobalSize != null)
            FlowerySizeManager.ApplySize(savedGlobalSize.Value);

        // Save global size whenever it changes
        FlowerySizeManager.SizeChanged += (_, size) => GallerySettings.SaveGlobalSize(size);

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            //DisableAvaloniaDataAnnotationValidation();
            desktop.MainWindow = new MainWindow(ShowUpdates);
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewLifetime)
        {
            //DisableAvaloniaDataAnnotationValidation();
            var mainView = new MainView();
            singleViewLifetime.MainView = mainView;
            // HookThemeVariant(mainView.ViewModel);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
