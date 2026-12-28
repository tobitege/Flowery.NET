using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Flowery.Localization;

namespace Flowery.NET.Gallery;

public partial class MainWindow : Window
{
    private GallerySettings.WindowPlacement? _restoredPlacement;
    private readonly Func<Window, Task>? _showUpdates;

    public MainWindow() : this(null) { }

    public MainWindow(Func<Window, Task>? showUpdates)
    {
        InitializeComponent();
        _showUpdates = showUpdates;
        UpdatesMenu.IsVisible = showUpdates is not null;

        UpdateFlowDirection();
        FloweryLocalization.CultureChanged += (_, _) => Dispatcher.UIThread.InvokeAsync(UpdateFlowDirection);

        RestoreWindowPlacement();
        Closing += (_, _) => SaveWindowPlacement();
    }

    private async void CheckForUpdatesClick(object? sender, RoutedEventArgs e)
    {
        if (_showUpdates is not null)
            await _showUpdates(this);
    }

    private void UpdateFlowDirection()
    {
        FlowDirection = FloweryLocalization.Instance.IsRtl ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
    }

    private void RestoreWindowPlacement()
    {
        var placement = GallerySettings.LoadWindowPlacement();
        if (placement == null)
            return;

        ApplySavedSize(placement);

        Position = new PixelPoint(placement.X, placement.Y);

        if (Enum.TryParse<WindowState>(placement.WindowState, ignoreCase: true, out var state))
        {
            if (state is WindowState.Maximized or WindowState.FullScreen)
                WindowState = state;
        }

        // The window is created on the primary monitor and then moved to the saved position. Moving it to a monitor
        // with another scale rounds its size down by a pixel or two, which added up over restarts, so the saved size
        // is applied again once the window is open.
        _restoredPlacement = placement;
        Opened += OnOpenedRestoreSize;
    }

    private void OnOpenedRestoreSize(object? sender, EventArgs e)
    {
        Opened -= OnOpenedRestoreSize;
        if (_restoredPlacement is { } placement && WindowState == WindowState.Normal)
            ApplySavedSize(placement);
    }

    // A size below 300 DIPs is no saved size: SaveWindowPlacement never writes one.
    private void ApplySavedSize(GallerySettings.WindowPlacement placement)
    {
        if (placement.Width >= 300)
            Width = placement.Width;
        if (placement.Height >= 300)
            Height = placement.Height;
    }

    private void SaveWindowPlacement()
    {
        var existing = GallerySettings.LoadWindowPlacement();
        var persistedState = WindowState switch
        {
            WindowState.Maximized => WindowState.Maximized,
            WindowState.FullScreen => WindowState.FullScreen,
            _ => WindowState.Normal
        };

        var width = Bounds.Width;
        var height = Bounds.Height;
        var x = Position.X;
        var y = Position.Y;

        // When not in normal state, keep the last known normal bounds if available.
        if (persistedState != WindowState.Normal && existing != null)
        {
            width = existing.Width;
            height = existing.Height;
            x = existing.X;
            y = existing.Y;
        }

        if (double.IsNaN(width) || width < 300)
            width = 1200;
        if (double.IsNaN(height) || height < 300)
            height = 800;

        GallerySettings.SaveWindowPlacement(new GallerySettings.WindowPlacement
        {
            X = x,
            Y = y,
            Width = width,
            Height = height,
            WindowState = persistedState.ToString()
        });
    }
}
