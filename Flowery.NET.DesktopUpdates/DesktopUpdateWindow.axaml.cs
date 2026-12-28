using System.Reflection;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Flowery.NET.DesktopUpdates;

public sealed partial class DesktopUpdateWindow : Window
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(10) };

    private sealed record Session(UpdateClient Client, Version Current, string StateDirectory, Func<Action, Task<bool>> Restart);

    private readonly Session? _session;
    private UpdateRelease? _release;
    private UpdateDownload? _download;
    private CancellationTokenSource? _operation;
    private bool _closed;

    public DesktopUpdateWindow() => InitializeComponent();

    private DesktopUpdateWindow(string product, string architecture, Version current, Func<Action, Task<bool>> restart) : this()
    {
        var client = new UpdateClient(Http, UpdateClient.PublicKey, product, architecture);
        var stateDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Flowery.NET." + product);
        _session = new Session(client, current, stateDirectory, restart);
        Status.Text = $"Installed version: {DisplayVersion(current)}";
        Check.IsEnabled = true;
        Closed += (_, _) =>
        {
            _closed = true;
            _operation?.Cancel();
            _download?.Dispose();
            _download = null;
        };
    }

    public static bool IsSupported => OperatingSystem.IsWindows() &&
        RuntimeInformation.ProcessArchitecture is Architecture.X64 or Architecture.Arm64;

    public static Task ShowAsync(Window owner, string product, Assembly assembly, Func<Action, Task<bool>> restart)
    {
        if (!IsSupported)
            throw new PlatformNotSupportedException("The desktop updater requires Windows x64 or ARM64.");
        var metadata = assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "FloweryUpdateVersion")?.Value;
        var current = Version.TryParse(metadata, out var version) ? version : assembly.GetName().Version!;
        var architecture = RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? "arm64" : "x64";
        return new DesktopUpdateWindow(product, architecture, current, restart).ShowDialog(owner);
    }

    private static string DisplayVersion(Version version) =>
        version.Revision > 0 ? version.ToString(4) : version.ToString(3);

    private async void CheckClick(object? sender, RoutedEventArgs e)
    {
        if (_session is not { } session)
            return;
        await RunAsync("Checking for updates…", async token =>
        {
            _download?.Dispose();
            _download = null;
            _release = null;
            _release = await session.Client.CheckAsync(session.Current, token);
            Status.Text = _release is { } release
                ? $"Version {DisplayVersion(release.Version)} is available."
                : "This app is up to date.";
        });
    }

    private async void InstallClick(object? sender, RoutedEventArgs e)
    {
        if (_release is not { } release || _session is not { } session)
            return;
        await RunAsync(_download is null ? "Downloading update…" : "Preparing to restart…", async token =>
        {
            if (_download is null)
            {
                Progress.Value = 0;
                Progress.IsVisible = true;
                var progress = new Progress<double>(value =>
                {
                    if (!_closed && !token.IsCancellationRequested)
                        Progress.Value = value;
                });
                var downloaded = await session.Client.DownloadAsync(release, session.StateDirectory, progress, token);
                if (token.IsCancellationRequested)
                {
                    downloaded.Dispose();
                    token.ThrowIfCancellationRequested();
                }
                _download = downloaded;
                Status.Text = "The verified update is ready. A portable copy will be left in place and the installer will update the per-user installation.";
                return;
            }

            var download = _download;
            if (!await session.Restart(() =>
                {
                    token.ThrowIfCancellationRequested();
                    using var installer = session.Client.StartInstaller(download.Path, release, Environment.ProcessId);
                    download.HandOffToInstaller();
                    _download = null;
                }))
                Status.Text = "Installation cancelled. The update is ready when you are.";
        });
    }

    private async Task RunAsync(string status, Func<CancellationToken, Task> action)
    {
        if (_operation is not null)
            return;
        using var operation = new CancellationTokenSource();
        _operation = operation;
        Status.Text = status;
        Check.IsEnabled = false;
        Install.IsEnabled = false;
        try { await action(operation.Token); }
        catch (OperationCanceledException) when (operation.IsCancellationRequested) { }
        catch (Exception ex)
        {
            _download?.Dispose();
            _download = null;
            if (!_closed)
                Status.Text = $"Update failed. {ex.Message}";
        }
        finally
        {
            _operation = null;
            if (!_closed)
            {
                Progress.IsVisible = false;
                Check.IsEnabled = true;
                Install.IsVisible = _release is not null;
                Install.IsEnabled = true;
                Install.Content = _download is null ? "Download update" : "Install and restart";
            }
        }
    }

    private void CloseClick(object? sender, RoutedEventArgs e) => Close();
}
