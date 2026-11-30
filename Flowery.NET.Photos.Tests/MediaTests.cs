using System.Globalization;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Platform;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Flowery.Controls;
using Flowery.NET.Photos.Models;
using Flowery.NET.Photos.Services;
using Flowery.NET.Photos.Views;
using SkiaSharp;
using Xunit;

namespace Flowery.NET.Photos.Tests;

/// <summary>Videos, animations and container metadata, with real files from ffmpeg and ImageMagick that Media/make_media.py writes.</summary>
public sealed class MediaTests
{
    private static string Media(string name) => Path.Combine(AppContext.BaseDirectory, "Media", name);

    // The EXIF block that make_media.py writes into every photo.
    [Theory]
    [InlineData("photo.avif")]
    public async Task PhotoContainersGiveTheirExifDateCameraAndPlace(string name)
    {
        var probe = await ImageMetadataReader.ProbeAsync(Media(name));

        Assert.NotNull(probe);
        Assert.Equal((64, 36), (probe.Value.Width, probe.Value.Height));
        Assert.Equal(new DateTime(2023, 4, 5, 6, 7, 8), probe.Value.DateTaken);
        Assert.Equal("Flowery Test Camera", probe.Value.CameraModel);
        Assert.Equal(52.52, probe.Value.Details?.Latitude ?? 0, 6);
        Assert.Equal(13.405, probe.Value.Details?.Longitude ?? 0, 6);
    }

    [Fact]
    public async Task RotatedMp4IsUprightAndGivesItsQuickTimeMetadata()
    {
        var probe = await ImageMetadataReader.ProbeAsync(Media("clip.mp4"));

        Assert.NotNull(probe);
        // The display matrix turns the 64 × 36 frames a quarter turn, as phones record upright videos.
        Assert.Equal((36, 64), (probe.Value.Width, probe.Value.Height));
        Assert.Equal(new DateTime(2024, 5, 6, 7, 8, 9, DateTimeKind.Utc).ToLocalTime(), probe.Value.DateTaken);
        var details = Assert.IsType<PhotoDetails>(probe.Value.Details);
        Assert.Equal(("H.264", 10d, 1d), (details.Codec, details.FrameRate, details.DurationSeconds));
        Assert.Equal((52.52, 13.405), (details.Latitude, details.Longitude));
    }

    [Theory]
    [InlineData("clip.mkv", "H.264", true)]
    public async Task MatroskaHeadersGiveSizeCodecFrameRateDurationAndDate(string name, string codec, bool dated)
    {
        var probe = await ImageMetadataReader.ProbeAsync(Media(name));

        Assert.NotNull(probe);
        Assert.Equal((64, 36), (probe.Value.Width, probe.Value.Height));
        var details = Assert.IsType<PhotoDetails>(probe.Value.Details);
        Assert.Equal((codec, 10d), (details.Codec, details.FrameRate));
        Assert.Equal(1, details.DurationSeconds ?? 0, 1);
        Assert.Equal(dated ? new DateTime(2024, 5, 6, 7, 8, 9, DateTimeKind.Utc).ToLocalTime() : null, probe.Value.DateTaken);
    }

    [AvaloniaFact]
    public async Task LibraryFindsVideosFiltersThemAndRereadsEntriesCachedBeforeTheNewReaders()
    {
        var root = Path.Combine(Path.GetTempPath(), "flowery-photos-tests", Guid.NewGuid().ToString("N"));
        var folder = Path.Combine(root, "library");
        Directory.CreateDirectory(folder);
        var photo = Path.Combine(folder, "photo.png");
        File.Copy(Media("photo.png"), photo);
        File.Copy(Media("clip.mp4"), Path.Combine(folder, "clip.mp4"));
        // Before the PNG reader the cache held this photo without its date and without a version.
        var info = new FileInfo(photo);
        await File.WriteAllTextAsync(Path.Combine(root, "metadata-cache.json"), System.Text.Json.JsonSerializer.Serialize(
            new Dictionary<string, object> { [photo] = new { Size = info.Length, Ticks = info.LastWriteTimeUtc.Ticks, Width = 64, Height = 36 } }),
            TestContext.Current.CancellationToken);
        var oldRoot = Environment.GetEnvironmentVariable("FLOWERY_STATE_ROOT");
        Environment.SetEnvironmentVariable("FLOWERY_STATE_ROOT", root);
        PhotosSettings.Initialize(root);
        var library = new PhotoLibrary();
        try
        {
            library.Initialize(Dispatcher.UIThread);
            library.AddFolder(folder);
            await library.RescanAsync();

            Assert.Equal(new DateTime(2023, 4, 5, 6, 7, 8), library.Items.Single(item => item.Path == photo).DateTaken);
            var video = Assert.Single(library.Query(new PhotoQuery { TypeFilter = PhotoTypeFilter.Video }));
            Assert.True(video.IsVideo);
            Assert.Equal((36, 64, 1d), (video.PixelWidth, video.PixelHeight, video.Details?.DurationSeconds));
            Assert.Empty(library.Query(new PhotoQuery { TypeFilter = PhotoTypeFilter.Other }));
            Assert.Equal(photo, Assert.Single(library.Query(new PhotoQuery { TypeFilter = PhotoTypeFilter.Png })).Path);
        }
        finally { await library.DisposeAsync(); Environment.SetEnvironmentVariable("FLOWERY_STATE_ROOT", oldRoot); }
    }

    [Fact]
    public void AnimatedGifGivesEachFrameOverThePreviousWithItsDuration()
    {
        using var animation = AnimatedImage.TryOpen(Media("animated.gif"));

        Assert.NotNull(animation);
        Assert.Equal((3, -1), (animation.FrameCount, animation.Repetitions));
        Assert.Equal(TimeSpan.FromMilliseconds(300), animation.TotalDuration);
        SKColor[] colors = [SKColors.Red, SKColors.Lime, SKColors.Blue];
        // Backwards, so every frame is decoded on top of a frame that is not the one before it in the cache.
        for (var index = 2; index >= 0; index--)
        {
            using var frame = animation.CopyFrame(index);
            Assert.Equal(colors[index], frame.GetPixel(8, 8));
        }
        Assert.Null(AnimatedImage.TryOpen(Media("photo.png")));
    }

    [AvaloniaFact]
    public async Task ViewerOffersPlaybackAndKeepingButNoEditingForAVideo()
    {
        var item = new PhotoItem(Media("clip.mp4")) { PixelWidth = 36, PixelHeight = 64 };
        item.Details = VideoMetadataReader.Probe(item.Path)?.Details;
        var viewer = new ViewerView();
        var window = new Window { Content = viewer, Width = 900, Height = 700 };
        try
        {
            window.Show();
            await viewer.OpenAsync(item, [item]);
            window.UpdateLayout();

            Assert.False(viewer.FindControl<TextBlock>("ErrorText")!.IsVisible, viewer.FindControl<TextBlock>("ErrorText")!.Text);
            Assert.True(viewer.FindControl<VideoPlayer>("Video")!.IsVisible);
            if (VideoPlayer.CanPlay)
            {
                // The bar follows the playing video; it stopped following when the player did not report playing at once.
                var play = viewer.GetVisualDescendants().OfType<DaisyButton>()
                    .Single(button => AutomationProperties.GetAutomationId(button) == "ViewerView.Video.play");
                await WaitUntilAsync(() => AutomationProperties.GetName(play) == Localization.PhotosLocalization.GetString("Photos_Pause"));
            }
            var actions = viewer.GetVisualDescendants().OfType<DaisyButton>().Where(button => button.Tag is string)
                .ToDictionary(button => (string)button.Tag!, button => button.IsEnabled);
            Assert.False(actions["edit"] || actions["slideshow"]);
            Assert.True(actions["favorite"] && actions["info"] && actions["delete"] && actions["left"] && actions["right"]);
            Assert.True(actions["zoomIn"] && actions["zoomOut"] && actions["fit"] && actions["actual"]);
            Assert.True(viewer.FindControl<Control>("ZoomSlider")!.IsVisible);
            void Run(string action) => Invoke(viewer.GetVisualDescendants().OfType<DaisyButton>().First(button => button.Tag as string == action));
            // A video turns for the view only.
            Run("right");
            var player = viewer.FindControl<VideoPlayer>("Video")!;
            var canvas = viewer.FindControl<PhotoCanvas>("Canvas")!;
            Assert.Equal(1, player.Turns);
            // Stopping belongs to thumbnails; the viewer goes back instead.
            Assert.False(player.GetVisualDescendants().OfType<DaisyButton>()
                .Single(button => AutomationProperties.GetAutomationId(button) == "ViewerView.Video.stop").IsVisible);
            Assert.Equal(1, canvas.State.Rotation);
            Assert.False(viewer.HasChanges);
            if (VideoPlayer.CanPlay)
            {
                // The frame lies where the canvas shows the still, turned and zoomed with it. It was turned around its own
                // corner and moved out of the player before.
                var frame = player.GetVisualDescendants().OfType<Image>().First();
                await WaitUntilAsync(() => frame.Source != null);
                Rect Shown()
                {
                    window.UpdateLayout();
                    var first = frame.TranslatePoint(default, canvas)!.Value;
                    var last = frame.TranslatePoint(new Point(frame.Bounds.Width, frame.Bounds.Height), canvas)!.Value;
                    var shown = new Rect(first, last).Normalize();
                    Assert.Equal(canvas.ImageBounds.Center.X, shown.Center.X, tolerance: 1);
                    Assert.Equal(canvas.ImageBounds.Center.Y, shown.Center.Y, tolerance: 1);
                    Assert.True(shown.Width <= canvas.ImageBounds.Width + 1 && shown.Height <= canvas.ImageBounds.Height + 1, $"{shown} in {canvas.ImageBounds}");
                    return shown;
                }
                var fitted = Shown();
                Assert.True(fitted.Width > fitted.Height, $"{fitted}");
                Run("zoomIn"); Run("zoomIn");
                Assert.True(Shown().Width > fitted.Width * 1.1, $"{Shown()} after {fitted}");
                Assert.True(canvas.Zoom > 0);

                // A click on the picture pauses it; dragging and the wheel are the canvas's.
                var play = player.GetVisualDescendants().OfType<DaisyButton>()
                    .Single(button => AutomationProperties.GetAutomationId(button) == "ViewerView.Video.play");
                var center = canvas.TranslatePoint(canvas.ImageBounds.Center, window)!.Value;
                window.MouseDown(center, Avalonia.Input.MouseButton.Left); window.MouseUp(center, Avalonia.Input.MouseButton.Left);
                await WaitUntilAsync(() => AutomationProperties.GetName(play) == Localization.PhotosLocalization.GetString("Photos_Play"));
                Run("fit");
                Assert.Equal(fitted, Shown());

                // As in a media player, a double click and Enter take the video to full screen and back, and it stays
                // paused; only Esc left full screen before. A point aside keeps the earlier click from counting.
                void DoubleClick(double offset)
                {
                    window.UpdateLayout();
                    var at = canvas.TranslatePoint(canvas.ImageBounds.Center, window)!.Value + new Point(offset, 0);
                    for (var click = 0; click < 2; click++)
                    {
                        window.MouseDown(at, Avalonia.Input.MouseButton.Left); window.MouseUp(at, Avalonia.Input.MouseButton.Left);
                    }
                }
                void Enter() => window.KeyPress(Avalonia.Input.Key.Enter, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Enter, null);
                // The first click of each double click plays or pauses the video, which can take a slow runner longer
                // than the double-click time.
                using var doubleClicks = LongDoubleClickTime();
                DoubleClick(10);
                Assert.Equal(WindowState.FullScreen, window.WindowState);
                Assert.Equal(0, canvas.Zoom);
                DoubleClick(-10);
                Assert.NotEqual(WindowState.FullScreen, window.WindowState);
                Enter();
                Assert.Equal(WindowState.FullScreen, window.WindowState);
                Enter();
                Assert.NotEqual(WindowState.FullScreen, window.WindowState);
                await Task.Delay(300, TestContext.Current.CancellationToken);
                Assert.Equal(Localization.PhotosLocalization.GetString("Photos_Play"), AutomationProperties.GetName(play));

                // The arrow keys jump through the video, here of one second, instead of going to another file.
                var position = player.GetVisualDescendants().OfType<DaisyRange>()
                    .Single(range => AutomationProperties.GetAutomationId(range) == "ViewerView.Video.Position");
                canvas.Focus();
                window.KeyPress(Avalonia.Input.Key.Right, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.ArrowRight, null);
                // The player reports its position from a worker; under load the jump shows a moment later.
                await WaitUntilAsync(() => Math.Abs(position.Value - position.Maximum) < 0.01);
                // A double click at the end goes to full screen and back and leaves the video there; its first click
                // started the video over before.
                DoubleClick(20);
                Assert.Equal(WindowState.FullScreen, window.WindowState);
                await Task.Delay(300, TestContext.Current.CancellationToken);
                Assert.Equal(position.Maximum, position.Value, 2);
                DoubleClick(-20);
                Assert.NotEqual(WindowState.FullScreen, window.WindowState);
                canvas.Focus();
                window.KeyPress(Avalonia.Input.Key.Left, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.ArrowLeft, null);
                await WaitUntilAsync(() => position.Value < 0.01);
                Assert.Same(item, viewer.Current);

                // Enter on a button of the bar stays the button's.
                var mute = player.GetVisualDescendants().OfType<DaisyButton>()
                    .Single(button => AutomationProperties.GetAutomationId(button) == "ViewerView.Video.mute");
                mute.Focus();
                Enter();
                Assert.True(player.IsMuted);
                Assert.NotEqual(WindowState.FullScreen, window.WindowState);
                // So does Space, which played or paused the video instead.
                window.KeyPress(Avalonia.Input.Key.Space, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Space, null);
                window.KeyRelease(Avalonia.Input.Key.Space, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Space, null);
                Assert.False(player.IsMuted);
                await Task.Delay(300, TestContext.Current.CancellationToken);
                Assert.Equal(Localization.PhotosLocalization.GetString("Photos_Play"), AutomationProperties.GetName(play));
            }
            viewer.BeginEditing();
            Assert.False(viewer.FindControl<Border>("SidePanel")!.IsVisible);
            Assert.EndsWith("0:01", viewer.FindControl<TextBlock>("ImageMetadata")!.Text);
        }
        finally { viewer.Dispose(); window.Close(); }
    }

    [AvaloniaFact]
    public async Task VideoTilePlaysInPlaceAndOpensTheViewerFromItsButtonOrInFullScreenOnEnter()
    {
        await using var gallery = await GalleryWindow.ShowAsync(("clip.mp4", "clip.mp4"), ("photo.png", "photo.png"));
        var (shell, window) = (gallery.Shell, gallery.Window);
        var video = Path.Combine(gallery.Folder, "clip.mp4");
        var viewer = shell.FindControl<ViewerView>("Viewer")!;
        PhotoTile Tile() => shell.FindControl<GalleryView>("Gallery")!.GetVisualDescendants().OfType<PhotoTile>().Single(tile => tile.Item.Path == video);
        bool Playing() => Tile().GetVisualDescendants().OfType<VideoPlayer>().Any(player => player.IsVisible);

        // The name shows in the bottom row while the pointer is over the thumbnail, not as a tooltip.
        bool NameShows() => Tile().GetVisualDescendants().OfType<TextBlock>().Any(text => text.Text == "clip.mp4" && text.IsEffectivelyVisible);
        Assert.Null(ToolTip.GetTip(Tile()));
        Assert.False(NameShows());
        window.MouseMove(Tile().TranslatePoint(new Point(Tile().Bounds.Width / 2, Tile().Bounds.Height / 2), window)!.Value);
        Assert.True(NameShows());

        if (VideoPlayer.CanPlay)
        {
            // From the keyboard P plays the video in its thumbnail, which only a click did, and Esc ends it.
            Tile().Focus();
            window.KeyPress(Avalonia.Input.Key.P, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.P, null);
            await WaitUntilAsync(Playing);
            Assert.True(Playing());
            window.KeyPress(Avalonia.Input.Key.Escape, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Escape, null);
            Assert.False(Playing());
        }
        Invoke(Tile());
        if (VideoPlayer.CanPlay)
        {
            await WaitUntilAsync(Playing);
            Assert.True(Playing());
            Assert.False(viewer.IsVisible);
            // A second click pauses in place.
            Invoke(Tile());
            Assert.True(Playing());
            Assert.False(viewer.IsVisible);
            var open = Tile().GetVisualDescendants().OfType<DaisyButton>()
                .Single(button => AutomationProperties.GetAutomationId(button) == "Photos.Tile.Open");
            Invoke(open);
        }
        await WaitUntilAsync(() => viewer is { IsVisible: true, IsBusy: false } && viewer.Current?.Path == video);
        // The keys reach the viewer through its canvas, which could not take the focus before the viewer's first layout:
        // a video opened first from the gallery took no key, not even Esc or Enter in full screen.
        await WaitUntilAsync(() => window.FocusManager!.GetFocusedElement() is PhotoCanvas);
        Assert.NotEqual(WindowState.FullScreen, window.WindowState);
        Assert.Null(PlayingTile());
        // The search box has nothing to search while one file is open.
        var search = shell.FindControl<TextBox>("Search")!;
        Assert.False(search.IsVisible);

        // A video opens without waiting for a still, before the viewer's first layout.
        window.UpdateLayout();
        Invoke(viewer.GetVisualDescendants().OfType<DaisyButton>().Single(button => button.Tag as string == "back"));
        await WaitUntilAsync(() => !viewer.IsVisible);
        Assert.True(search.IsVisible);
        window.UpdateLayout();
        Tile().Focus();
        window.KeyPress(Avalonia.Input.Key.Enter, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Enter, null);
        await WaitUntilAsync(() => viewer is { IsVisible: true, IsBusy: false });
        Assert.Equal(WindowState.FullScreen, window.WindowState);
        viewer.Stop();

        VideoPlayer? PlayingTile() => shell.FindControl<GalleryView>("Gallery")!.GetVisualDescendants().OfType<VideoPlayer>().FirstOrDefault();
    }

#if WINDOWS
    [Theory]
    [InlineData("clip.mp4")]
    public void AVideoStillComesFromThePlayerUprightAndAtItsSize(string name)
    {
        // The player, not the shell, whose thumbnails waited twenty seconds after the folder dialog of Browse… on a
        // network drive.
        var watch = System.Diagnostics.Stopwatch.StartNew();
        using var still = PhotoDecoder.Load(Media(name), 400, TestContext.Current.CancellationToken);
        var details = VideoMetadataReader.Probe(Media(name))!.Value;
        Assert.Equal(details.Width > details.Height, still.Width > still.Height);
        Assert.Equal(details.Width / (double)details.Height, still.Width / (double)still.Height, 1);
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(5), $"{watch.Elapsed}");
        // A frame, not an empty or black picture: the test clips are coloured bars.
        var row = Enumerable.Range(0, 8).Select(step => still.GetPixel(step * still.Width / 8, still.Height / 2)).ToList();
        Assert.True(row.Any(pixel => pixel.Red + pixel.Green + pixel.Blue > 200), $"{still.Width}x{still.Height} {string.Join(" ", row)}");
    }

    [Theory]
    [InlineData("a#b", "c#d.mp4")]
    public async Task AVideoOpensFromAPathWithCharactersThatMeanSomethingInAUri(string folderName, string fileName)
    {
        var folder = Path.Combine(Path.GetTempPath(), "flowery-photos-tests", Guid.NewGuid().ToString("N"), folderName);
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, fileName);
        File.Copy(Media("clip.mp4"), path);
        Assert.Equal(path, WindowsVideoPlayback.FileUri(path).LocalPath);

        // The player opens it by URI, which skips the shell that a folder dialog can keep busy for seconds.
        var playback = new WindowsVideoPlayback(64);
        var opened = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        playback.Opened += error => opened.TrySetResult(error);
        try
        {
            await playback.OpenAsync(path);
            Assert.Null(await opened.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken));
        }
        finally { await playback.DisposeAsync(); }
    }

    [Fact]
    public async Task PlaybackNeverMakesItsCallerWaitForTheWindowsPlayer()
    {
        var playback = new WindowsVideoPlayback(64);
        using var release = new ManualResetEventSlim();
        // The player is busy, as it can be for seconds while the system reads the stills of many videos on a network
        // drive. Clicking a video then made the app stop answering until the gallery had loaded.
        var busy = playback.Run(_ => release.Wait());
        var watch = System.Diagnostics.Stopwatch.StartNew();
        playback.IsMuted = true;
        playback.Play();
        Assert.True(playback.IsPlaying);
        _ = playback.Position + playback.Duration;
        playback.Position = TimeSpan.FromSeconds(1);
        var opening = playback.OpenAsync(Media("clip.mp4"));
        playback.Pause();
        var closing = playback.DisposeAsync();
        Assert.True(watch.ElapsedMilliseconds < 500, $"{watch.ElapsedMilliseconds} ms");
        Assert.False(closing.IsCompleted);

        // Once the player is free, the calls run in order and closing lets go of it.
        release.Set();
        await busy.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        await closing.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        Assert.True(opening.IsCompleted);
    }
#endif

    // A copy of a medium in a folder of its own, so no thumbnail of it is cached yet.
    private static string Fresh(string medium, string name)
    {
        var folder = Path.Combine(Path.GetTempPath(), "flowery-photos-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, name);
        File.Copy(Media(medium), path);
        return path;
    }

    [AvaloniaFact]
    public async Task ThumbnailsComeFromTheDiskCacheOnceMadeAndTheCacheKeepsItsSize()
    {
        var path = Fresh("photo.png", "cached.png");
        var item = new PhotoItem(path) { DateModified = File.GetLastWriteTime(path), FileSize = new FileInfo(path).Length };
        var token = TestContext.Current.CancellationToken;
        using (var made = await ThumbnailLoader.LoadAsync(item, 180, token)) Assert.NotNull(made);

        // The file no longer decodes, so a thumbnail can only come from the cache on disk, as after a restart.
        await File.WriteAllTextAsync(path, "not a picture any more", token);
        ThumbnailLoader.ClearMemory();
        using (var cached = await ThumbnailLoader.LoadAsync(item, 180, token)) Assert.NotNull(cached);

        // Pruning keeps the most recently used thumbnails within the size.
        var previous = PhotosSettings.StateDirectory;
        PhotosSettings.Initialize(Path.Combine(Path.GetTempPath(), "flowery-photos-tests", Guid.NewGuid().ToString("N")));
        try
        {
            foreach (var key in new[] { "old", "middle", "new" })
            {
                ThumbnailDiskCache.Write(key, new byte[1000]);
                foreach (var file in Directory.GetFiles(ThumbnailDiskCache.Folder))
                    File.SetLastWriteTimeUtc(file, File.GetLastWriteTimeUtc(file).AddMinutes(-1));
            }
            Assert.NotNull(ThumbnailDiskCache.Read("old"));
            ThumbnailDiskCache.Prune(2500);
            Assert.NotNull(ThumbnailDiskCache.Read("old"));
            Assert.NotNull(ThumbnailDiskCache.Read("new"));
            Assert.Null(ThumbnailDiskCache.Read("middle"));
        }
        finally { PhotosSettings.Initialize(previous); }
    }

    [Fact]
    public async Task TheDiskCacheIsPrunedAgainDuringALongSessionAndDropsWritesACrashCutShort()
    {
        var previous = PhotosSettings.StateDirectory;
        PhotosSettings.Initialize(Path.Combine(Path.GetTempPath(), "flowery-photos-tests", Guid.NewGuid().ToString("N")));
        try
        {
            Directory.CreateDirectory(ThumbnailDiskCache.Folder);
            var stale = Path.Combine(ThumbnailDiskCache.Folder, "cut-short.webp.0.tmp");
            var writing = Path.Combine(ThumbnailDiskCache.Folder, "writing.webp.1.tmp");
            await File.WriteAllBytesAsync(stale, new byte[10], TestContext.Current.CancellationToken);
            await File.WriteAllBytesAsync(writing, new byte[10], TestContext.Current.CancellationToken);
            File.SetLastWriteTimeUtc(stale, DateTime.UtcNow.AddHours(-2));

            // The cache was pruned once a session, however much a session wrote, and left such halves for good.
            ThumbnailDiskCache.Write("large", new byte[ThumbnailDiskCache.PruneEvery]);
            for (var waited = 0; File.Exists(stale); waited += 20)
            {
                Assert.True(waited < 5000, "The cache was not pruned.");
                await Task.Delay(20, TestContext.Current.CancellationToken);
            }
            Assert.True(File.Exists(writing));
            Assert.NotNull(ThumbnailDiskCache.Read("large"));
        }
        finally { PhotosSettings.Initialize(previous); }
    }

    [AvaloniaFact]
    public async Task AThumbnailCutShortInTheDiskCacheIsMadeAgainFromItsFile()
    {
        var path = Fresh("photo.png", "cut-short.png");
        var item = new PhotoItem(path) { DateModified = File.GetLastWriteTime(path), FileSize = new FileInfo(path).Length };
        var token = TestContext.Current.CancellationToken;
        var previous = PhotosSettings.StateDirectory;
        PhotosSettings.Initialize(Path.Combine(Path.GetTempPath(), "flowery-photos-tests", Guid.NewGuid().ToString("N")));
        try
        {
            using (var made = await ThumbnailLoader.LoadAsync(item, 180, token)) Assert.NotNull(made);
            var cached = Assert.Single(Directory.GetFiles(ThumbnailDiskCache.Folder, "*.webp"));

            // A crash or a full disk left half a file behind; it once took the app down when its thumbnail came up.
            var bytes = await File.ReadAllBytesAsync(cached, token);
            await File.WriteAllBytesAsync(cached, bytes[..16], token);
            ThumbnailLoader.ClearMemory();
            using (var again = await ThumbnailLoader.LoadAsync(item, 180, token)) Assert.NotNull(again);
            Assert.Equal(bytes.Length, new FileInfo(cached).Length);
        }
        finally
        {
            ThumbnailLoader.ClearMemory();
            PhotosSettings.Initialize(previous);
        }
    }

    [AvaloniaFact]
    public async Task ABrowseThatEndsWhileAPhotoIsOpenLeavesTheViewerInFront()
    {
        await using var gallery = await GalleryWindow.ShowAsync(("photo.png", "photo.png"));
        var shell = gallery.Shell;
        var elsewhere = Path.GetDirectoryName(Fresh("exif.jpg", "elsewhere.jpg"))!;
        // On a network drive reading a folder can take minutes; the user opens a photo meanwhile.
        var browsing = shell.BrowseFolderAsync(elsewhere);
        await shell.OpenFileAsync(Path.Combine(gallery.Folder, "photo.png"));
        await browsing;
        Assert.True(shell.FindControl<ViewerView>("Viewer")!.IsVisible);
        Assert.False(shell.FindControl<GalleryView>("Gallery")!.IsVisible);
    }

    [AvaloniaFact]
    public async Task APlayingThumbnailPlaysOnWhenTheGalleryBuildsItsRowsAnew()
    {
        if (!VideoPlayer.CanPlay) return;
        await using var gallery = await GalleryWindow.ShowAsync(("clip.mp4", "clip.mp4"), ("photo.png", "photo.png"));
        var view = gallery.Shell.FindControl<GalleryView>("Gallery")!;
        PhotoTile? Tile() => view.GetVisualDescendants().OfType<PhotoTile>().SingleOrDefault(tile => tile.Item.IsVideo);
        void Settle() { gallery.Window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); }
        static TimeSpan PositionOf(VideoPlayer player) => TimeSpan.FromSeconds(player.GetVisualDescendants().OfType<DaisyRange>()
            .Single(range => AutomationProperties.GetAutomationId(range) == "ViewerView.Video.Position").Value);
        var before = Tile()!;
        Invoke(before);
        await WaitUntilAsync(() => before.GetVisualDescendants().OfType<VideoPlayer>().Any());
        var player = before.GetVisualDescendants().OfType<VideoPlayer>().Single();

        // The end of a scan builds the rows anew; the playing thumbnail left the tree, and its video stopped, which on
        // a network drive happened to every video started while the library was still being read.
        await gallery.Library.RescanAsync();
        Settle();
        var after = Tile()!;
        Assert.NotSame(before, after);
        Assert.Same(player, after.GetVisualDescendants().OfType<VideoPlayer>().SingleOrDefault());
        Assert.True(player.IsVisible);

        // Deleting another file from the list builds the rows anew as well.
        var position = TimeSpan.Zero;
        await WaitUntilAsync(() => (position = PositionOf(player)) > TimeSpan.Zero);
        var photo = gallery.Library.Items.Single(item => !item.IsVideo);
        Assert.Equal(1, await gallery.Library.DeleteAsync([photo]));
        Settle();
        Assert.Same(player, Tile()!.GetVisualDescendants().OfType<VideoPlayer>().SingleOrDefault());
        Assert.True(player.IsVisible);
        Assert.True(PositionOf(player) >= position, $"{PositionOf(player)} after {position}");

        // A thumbnail that leaves for good takes its video along.
        view.Search("photo.png");
        Settle();
        Assert.Null(Tile());
        Assert.False(player.IsVisible);
    }

    [AvaloniaFact]
    public async Task DirectlyOpenedPhotoCanBeFavoritedWithoutRescanningTheLibrary()
    {
        await using var gallery = await GalleryWindow.ShowAsync(("photo.png", "photo.png"));
        var photo = Assert.Single(gallery.Library.Items);
        await gallery.Shell.OpenFileAsync(photo.Path);
        var viewer = gallery.Shell.FindControl<ViewerView>("Viewer")!;
        Assert.Same(photo, viewer.Current);

        gallery.Window.KeyPress(Avalonia.Input.Key.F, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.F, null);
        Assert.Same(photo, Assert.Single(gallery.Library.Query(new PhotoQuery { Source = PhotoSourceKind.Favorites })));
    }

    [AvaloniaFact]
    public async Task DeletingAVideoThatPlaysInItsThumbnailStopsItAndDeletesTheFile()
    {
        if (!VideoPlayer.CanPlay || !OperatingSystem.IsWindows()) return;
        await using var gallery = await GalleryWindow.ShowAsync(("clip.mp4", "clip.mp4"), ("photo.png", "photo.png"));
        var view = gallery.Shell.FindControl<GalleryView>("Gallery")!;
        var tile = view.GetVisualDescendants().OfType<PhotoTile>().Single(tile => tile.Item.IsVideo);
        Invoke(tile);
        await WaitUntilAsync(() => tile.GetVisualDescendants().OfType<VideoPlayer>().Any());
        var player = tile.GetVisualDescendants().OfType<VideoPlayer>().Single();
        var position = player.GetVisualDescendants().OfType<DaisyRange>()
            .Single(range => AutomationProperties.GetAutomationId(range) == "ViewerView.Video.Position");
        await WaitUntilAsync(() => position.Value > 0);

        // The video stops before its file goes, so the player lets go of it first; it used to play on from a deleted
        // file, which on some drives also keeps the file from going.
        var confirm = PhotosSettings.ConfirmDelete;
        PhotosSettings.ConfirmDelete = false;
        try
        {
            tile.Item.IsSelected = true;
            Invoke(gallery.Shell.FindControl<DaisyButton>("BatchDelete")!);
            Assert.False(player.IsVisible);
            Assert.True(File.Exists(tile.Item.Path));
            await WaitUntilAsync(() => !File.Exists(tile.Item.Path) && !gallery.Library.Items.Any(item => item.IsVideo));
        }
        finally { PhotosSettings.ConfirmDelete = confirm; }
    }

    [AvaloniaFact]
    public async Task TheKeyboardGoesThroughTheWholeGalleryAndKeepsAThumbnailFocused()
    {
        // The timeline, whose keys stay its own, shows only with a date order and when chosen.
        PhotosSettings.SortMode = PhotoSortMode.DateTakenNewest;
        PhotosSettings.ShowTimeline = true;
        try
        {
            var names = Enumerable.Range(0, 150).Select(index => ($"p{index:000}.png", "photo.png")).ToArray();
            await using var gallery = await GalleryWindow.ShowAsync(names);
            var (shell, window) = (gallery.Shell, gallery.Window);
            var view = shell.FindControl<GalleryView>("Gallery")!;
            var viewer = shell.FindControl<ViewerView>("Viewer")!;
            var scroller = view.FindControl<ListBox>("Rows")!.GetVisualDescendants().OfType<ScrollViewer>().First();
            PhotoTile Focused() => Assert.IsType<PhotoTile>(window.FocusManager!.GetFocusedElement());
            int At() => view.Items.ToList().FindIndex(item => item.Path == Focused().Item.Path);
            void Press(Avalonia.Input.Key key, bool ctrl = false, bool shift = false)
            {
                var modifiers = (ctrl ? Avalonia.Input.RawInputModifiers.Control : Avalonia.Input.RawInputModifiers.None)
                    | (shift ? Avalonia.Input.RawInputModifiers.Shift : Avalonia.Input.RawInputModifiers.None);
                window.KeyPress(key, modifiers, Avalonia.Input.PhysicalKey.None, null);
                window.UpdateLayout();
                // The focused thumbnail is on the screen.
                var top = Focused().TranslatePoint(default, scroller)!.Value.Y;
                Assert.InRange(top, -1, scroller.Viewport.Height - Focused().Bounds.Height + 1);
            }

            // Without any focus, as right after the gallery opens, the shortcuts did nothing: the page took them, and
            // the keys of a window without focus never reach a page.
            window.KeyPress(Avalonia.Input.Key.A, Avalonia.Input.RawInputModifiers.Control, Avalonia.Input.PhysicalKey.A, null);
            Assert.Equal(names.Length, view.Selected.Count);
            window.KeyPress(Avalonia.Input.Key.Escape, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Escape, null);
            Assert.Empty(view.Selected);
            // Without any focus an arrow key focuses the first thumbnail on the screen, not the one after it, and Page Down,
            // which did nothing, pages.
            Press(Avalonia.Input.Key.Right);
            Assert.Equal((0, 0d), (At(), scroller.Offset.Y));
            // Ctrl+F goes to the search box, and Down from there to the first thumbnail; only Tab did, through every button.
            window.KeyPress(Avalonia.Input.Key.F, Avalonia.Input.RawInputModifiers.Control, Avalonia.Input.PhysicalKey.F, null);
            Assert.Same(shell.FindControl<TextBox>("Search"), window.FocusManager!.GetFocusedElement());
            Press(Avalonia.Input.Key.Down);
            Assert.Equal(0, At());
            Press(Avalonia.Input.Key.PageDown);
            Assert.True(scroller.Offset.Y > 0);
            var start = At();
            Press(Avalonia.Input.Key.Right);
            Assert.Equal(start + 1, At());
            // A move down handed the focus to a text box, which then took every key.
            Press(Avalonia.Input.Key.Down);
            var perRow = At() - start - 1;
            Assert.True(perRow > 1, $"{perRow} thumbnails a row");
            Press(Avalonia.Input.Key.Left);
            Press(Avalonia.Input.Key.Home);
            Assert.Equal(start + perRow, At());
            Press(Avalonia.Input.Key.End);
            Assert.Equal(start + 2 * perRow - 1, At());
            // Page Down scrolled the focused thumbnail away, which left no focus.
            var offset = scroller.Offset.Y;
            Press(Avalonia.Input.Key.PageDown); Press(Avalonia.Input.Key.PageDown);
            Assert.True(scroller.Offset.Y > offset);
            Press(Avalonia.Input.Key.PageUp);
            Press(Avalonia.Input.Key.End, ctrl: true);
            Assert.Equal(names.Length - 1, At());
            Press(Avalonia.Input.Key.PageUp, ctrl: true);
            Assert.Equal((0, 0d), (At(), scroller.Offset.Y));
            Press(Avalonia.Input.Key.PageDown, ctrl: true);
            Assert.Equal(names.Length - 1, At());
            Press(Avalonia.Input.Key.Home, ctrl: true);
            Assert.Equal(0, At());

            // Shift with the moves selects from thumbnail to thumbnail, as Shift with a click does, and a move back lets
            // go again.
            Press(Avalonia.Input.Key.Right, shift: true); Press(Avalonia.Input.Key.Right, shift: true);
            Assert.Equal(3, view.Selected.Count);
            Press(Avalonia.Input.Key.Left, shift: true);
            Assert.Equal(2, view.Selected.Count);
            window.KeyPress(Avalonia.Input.Key.Escape, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Escape, null);
            Assert.Empty(view.Selected);

            // Back from the viewer, the keys go on from the photo shown there.
            Press(Avalonia.Input.Key.PageDown);
            window.KeyPress(Avalonia.Input.Key.Enter, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Enter, null);
            await WaitUntilAsync(() => viewer is { IsVisible: true, IsBusy: false });
            // Enter takes a photo out of full screen as well.
            window.KeyPress(Avalonia.Input.Key.F11, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.F11, null);
            Assert.Equal(WindowState.FullScreen, window.WindowState);
            window.KeyPress(Avalonia.Input.Key.Enter, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Enter, null);
            Assert.NotEqual(WindowState.FullScreen, window.WindowState);
            var shown = viewer.Current!.Path;
            window.KeyPress(Avalonia.Input.Key.Right, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.None, null);
            await WaitUntilAsync(() => viewer.Current!.Path != shown && !viewer.IsBusy);
            var last = viewer.Current!.Path;
            // The viewer takes its keys wherever the focus is, here on the side bar; Esc did nothing from there.
            var navigation = shell.GetVisualDescendants().OfType<DaisyButton>().Single(button => button.Tag as string == "Gallery");
            navigation.Focus();
            window.KeyPress(Avalonia.Input.Key.Escape, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Escape, null);
            await WaitUntilAsync(() => !viewer.IsVisible);
            window.UpdateLayout();
            Assert.Equal(last, Focused().Item.Path);
            // Shift selects from the thumbnail that has the focus. Back from the viewer it began where an earlier move
            // had ended and selected files nobody meant, which Delete would then have taken.
            Press(Avalonia.Input.Key.Right, shift: true);
            Assert.Equal(2, view.Selected.Count);
            // Back over where it began, the range turns around.
            Press(Avalonia.Input.Key.Left, shift: true); Press(Avalonia.Input.Key.Left, shift: true);
            Assert.Equal(2, view.Selected.Count);
            Assert.Contains(view.Selected, item => item.Path == last);
            window.KeyPress(Avalonia.Input.Key.Escape, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Escape, null);
            Assert.Empty(view.Selected);
            offset = scroller.Offset.Y;
            Press(Avalonia.Input.Key.PageDown);
            Assert.True(scroller.Offset.Y > offset);
            Press(Avalonia.Input.Key.Down);

            // Delete takes the thumbnail with the focus when nothing is selected; it did nothing.
            if (OperatingSystem.IsWindows())
            {
                var confirm = PhotosSettings.ConfirmDelete;
                PhotosSettings.ConfirmDelete = false;
                try
                {
                    var place = At();
                    var gone = Focused().Item.Path;
                    var count = view.Items.Count;
                    List<DaisyAlertVariant> notices = [];
                    shell.FindControl<DaisyToast>("Notifications")!.Items.CollectionChanged += (_, e) =>
                        notices.AddRange(e.NewItems?.OfType<DaisyAlert>().Select(alert => alert.Variant) ?? []);
                    // A held key repeats while the file goes; it is one deletion, with no failure for the repeats.
                    for (var press = 0; press < 3; press++) window.KeyPress(Avalonia.Input.Key.Delete, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Delete, null);
                    await WaitUntilAsync(() => view.Items.All(item => item.Path != gone) && !File.Exists(gone));
                    // The focus goes to the thumbnail that takes its place, so the keys go on from there; it went nowhere.
                    await WaitUntilAsync(() => window.FocusManager!.GetFocusedElement() is PhotoTile);
                    Assert.Equal((place, count - 1), (At(), view.Items.Count));
                    await Task.Delay(300, TestContext.Current.CancellationToken);
                    Assert.Equal([DaisyAlertVariant.Success], notices);
                }
                finally { PhotosSettings.ConfirmDelete = confirm; }
                window.UpdateLayout();

                // The question before one file goes names the file, and Esc keeps the file and the focus.
                var asks = PhotosSettings.ConfirmDelete;
                PhotosSettings.ConfirmDelete = true;
                try
                {
                    var kept = Focused().Item;
                    for (var press = 0; press < 3; press++) window.KeyPress(Avalonia.Input.Key.Delete, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Delete, null);
                    var prompt = Assert.Single(window.OwnedWindows.OfType<PromptDialog>());
                    Assert.Contains(kept.FileName, prompt.FindControl<TextBlock>("Message")!.Text);
                    prompt.KeyPress(Avalonia.Input.Key.Escape, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Escape, null);
                    await WaitUntilAsync(() => window.FocusManager!.GetFocusedElement() is PhotoTile);
                    Assert.Equal(kept.Path, Focused().Item.Path);
                    Assert.True(File.Exists(kept.Path));
                    // A thumbnail that has the focus from a click does not show it, and Delete leaves its file alone.
                    var clicked = Focused();
                    navigation.Focus();
                    clicked.Focus();
                    Assert.Same(clicked, Focused());
                    window.KeyPress(Avalonia.Input.Key.Delete, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Delete, null);
                    Assert.Empty(window.OwnedWindows.OfType<PromptDialog>());
                }
                finally { PhotosSettings.ConfirmDelete = asks; }
            }

            // From the side bar the page keys page through the gallery; its arrow keys stay its own.
            navigation.Focus();
            offset = scroller.Offset.Y;
            Press(Avalonia.Input.Key.PageUp);
            Assert.True(scroller.Offset.Y < offset);

            // The timeline keeps its own keys; the gallery took its Page Down and the focus with it.
            var timeline = view.FindControl<GalleryTimeline>("Timeline")!;
            timeline.Focus();
            window.KeyPress(Avalonia.Input.Key.PageDown, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.None, null);
            Assert.Same(timeline, window.FocusManager!.GetFocusedElement());

            // A shell that does not show takes no keys.
            shell.IsVisible = false;
            window.KeyPress(Avalonia.Input.Key.A, Avalonia.Input.RawInputModifiers.Control, Avalonia.Input.PhysicalKey.A, null);
            Assert.Empty(view.Selected);
            shell.IsVisible = true;
        }
        finally { PhotosSettings.ShowTimeline = false; }
    }

    [AvaloniaFact]
    public async Task TheGalleryScrollsWithAFullScrollbarShowsTheMonthAndGoesToAFirstLetter()
    {
        PhotosSettings.SortMode = PhotoSortMode.DateTakenNewest;
        // No name starts with i, so only the Turkish dotless ı of ışık stands for I.
        var names = "abcdefghjk".SelectMany(letter => Enumerable.Range(0, 6).Select(index => ($"{letter}{index}.png", "photo.png")))
            // A decomposed umlaut, as macOS keeps names, and an emoji of two code units, which took the gallery down.
            .Append(("äpfel.png", "photo.png")).Append(("😀party.png", "photo.png")).Append(("7up.png", "photo.png")).Append(("ışık.png", "photo.png")).Append(("öl.png", "photo.png")).ToArray();
        await using var gallery = await GalleryWindow.ShowAsync(names);
        var window = gallery.Window;
        var view = gallery.Shell.FindControl<GalleryView>("Gallery")!;
        var scroller = view.FindControl<ListBox>("Rows")!.GetVisualDescendants().OfType<ScrollViewer>().First();
        var timeline = view.FindControl<GalleryTimeline>("Timeline")!;
        var letters = view.FindControl<GalleryLetters>("Letters")!;
        // The letters do not depend on the machine's culture; a Linux container's invariant culture put ı under #.
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        try
        {
            // A full scrollbar, not a thin line, and the month of the topmost photo in the header; the timeline, which
            // made scrolling through hundreds of photos jumpy, is an option.
            Assert.False(scroller.AllowAutoHide);
            Assert.False(timeline.IsVisible);
            Assert.Equal(GalleryLayout.FormatGroupTitle(view.Items[0].SortDate, PhotoGroupMode.Month, Localization.PhotosLocalization.CurrentCulture),
                view.FindControl<TextBlock>("DateChip")!.Text);
            view.FindControl<DaisyCheckBox>("ShowTimeline")!.IsChecked = true;
            Assert.True(timeline.IsVisible);
            view.FindControl<DaisyCheckBox>("ShowTimeline")!.IsChecked = false;

            // Sorted by name, the first letters take the timeline's place; those no file starts with are dimmed.
            view.FindControl<DaisySelect>("Sort")!.SelectedIndex = (int)PhotoSortMode.NameAscending;
            window.UpdateLayout();
            Assert.True(letters.IsVisible);
            Assert.False(timeline.IsVisible);
            DaisyButton Letter(string id) => letters.GetVisualDescendants().OfType<DaisyButton>()
                .Single(button => AutomationProperties.GetAutomationId(button) == "GalleryView.Letter." + id);
            Assert.Equal((false, true, true, true, true, true), (Letter("Q").IsEnabled, Letter("C").IsEnabled,
                Letter("Digits").IsEnabled, Letter("Ä").IsEnabled, Letter("Other").IsEnabled, Letter("I").IsEnabled));
            // The bar is one tab stop, with the arrow keys from letter to letter; Tab went through all 31 before.
            Letter("C").Focus();
            window.KeyPress(Avalonia.Input.Key.Down, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.ArrowDown, null);
            Assert.Same(Letter("D"), window.FocusManager!.GetFocusedElement());
            // Dimmed letters are passed over, here L to Z; Home and End go to the first and last letter with files.
            Letter("K").Focus();
            window.KeyPress(Avalonia.Input.Key.Down, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.ArrowDown, null);
            Assert.Same(Letter("Ä"), window.FocusManager!.GetFocusedElement());
            window.KeyPress(Avalonia.Input.Key.End, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.End, null);
            Assert.Same(Letter("Other"), window.FocusManager!.GetFocusedElement());
            window.KeyPress(Avalonia.Input.Key.Home, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Home, null);
            Assert.Same(Letter("Digits"), window.FocusManager!.GetFocusedElement());
            Letter("D").Focus();
            window.KeyPress(Avalonia.Input.Key.Tab, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.Tab, null);
            Assert.DoesNotContain(window.FocusManager!.GetFocusedElement(), letters.GetVisualDescendants().OfType<DaisyButton>());

            // A letter puts the row of its first file at the top and focuses the file.
            Invoke(Letter("C"));
            window.UpdateLayout();
            var focused = Assert.IsType<PhotoTile>(window.FocusManager!.GetFocusedElement());
            Assert.Equal("c0.png", focused.Item.FileName);
            Assert.True(scroller.Offset.Y > 0);
            Assert.InRange(focused.TranslatePoint(default, scroller)!.Value.Y, -1, 12);

            // Digits and umlauts are optional: without their entries 7up goes to # and öl to O, which had no file.
            Assert.False(Letter("O").IsEnabled);
            view.FindControl<DaisyCheckBox>("LetterDigits")!.IsChecked = false;
            view.FindControl<DaisyCheckBox>("LetterUmlauts")!.IsChecked = false;
            window.UpdateLayout();
            Assert.Equal((false, false, true), (Letter("Digits").IsVisible, Letter("Ö").IsVisible, Letter("O").IsEnabled));
            Assert.Equal(GalleryLetters.Other, letters.LetterFor("7up.png"));
            Invoke(Letter("O"));
            Assert.Equal("öl.png", Assert.IsType<PhotoTile>(window.FocusManager!.GetFocusedElement()).Item.FileName);

            view.FindControl<DaisyCheckBox>("ShowLetters")!.IsChecked = false;
            Assert.False(letters.IsVisible);

            // In a short window the bar shrinks as a whole; squeezed into it, the last letters ran past its bottom.
            var shortBar = new GalleryLetters();
            var shortWindow = new Window { Content = new Border { Child = shortBar, Width = 40, Height = 200, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top }, Width = 300, Height = 400 };
            shortWindow.Show();
            try
            {
                shortWindow.UpdateLayout();
                var grid = shortBar.GetVisualDescendants().OfType<UniformGrid>().Single();
                var laidOut = grid.Bounds.Height;
                grid.Measure(new Size(grid.Bounds.Width, double.PositiveInfinity));
                Assert.True(laidOut >= grid.DesiredSize.Height - 0.5, $"{laidOut} for {grid.DesiredSize.Height}");
            }
            finally { shortWindow.Close(); }
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
            PhotosSettings.ShowTimeline = false;
            PhotosSettings.ShowLetters = true;
            PhotosSettings.LetterDigits = true;
            PhotosSettings.LetterUmlauts = true;
            PhotosSettings.SortMode = PhotoSortMode.DateTakenNewest;
        }
    }

    [AvaloniaFact]
    public async Task TheViewerKeepsItsKeysWhenTheFocusedControlGoesAndShowsItsControlsForTheKeyboard()
    {
        var item = new PhotoItem(Media("photo.png"));
        var viewer = new ViewerView();
        var window = new Window { Content = viewer, Width = 900, Height = 700 };
        try
        {
            window.Show();
            await viewer.OpenAsync(item, [item, new PhotoItem(Media("exif.jpg"))]);
            window.UpdateLayout();
            var canvas = viewer.FindControl<PhotoCanvas>("Canvas")!;
            var toolbar = viewer.FindControl<Grid>("Toolbar")!;
            var side = viewer.FindControl<Border>("SidePanel")!;
            void Press(Avalonia.Input.Key key)
            {
                window.KeyPress(key, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.None, null);
                window.UpdateLayout();
            }
            object? Focused() => window.FocusManager!.GetFocusedElement();
            await WaitUntilAsync(() => Focused() == canvas);

            // Esc closed the side panel and with it the button that had the focus; no key reached the viewer after that.
            Press(Avalonia.Input.Key.I);
            Assert.True(side.IsVisible);
            side.GetVisualDescendants().OfType<DaisyButton>().First(button => button is { IsEffectivelyVisible: true, IsEffectivelyEnabled: true }).Focus();
            Assert.NotSame(canvas, Focused());
            Press(Avalonia.Input.Key.Escape);
            Assert.False(side.IsVisible);
            Assert.Same(canvas, Focused());

            // In full screen an arrow that was clicked hides with the other controls after three seconds. The focus went
            // with it, and neither Esc nor Enter left full screen.
            Press(Avalonia.Input.Key.F11);
            Assert.Equal(WindowState.FullScreen, window.WindowState);
            viewer.FindControl<DaisyButton>("NextButton")!.Focus();
            await WaitUntilAsync(() => toolbar.Opacity == 0);
            Assert.Same(canvas, Focused());
            Press(Avalonia.Input.Key.Escape);
            Assert.NotEqual(WindowState.FullScreen, window.WindowState);

            // Tab went to controls nobody could see; they show when the keyboard reaches one.
            Press(Avalonia.Input.Key.F11);
            var at = canvas.TranslatePoint(new Point(canvas.Bounds.Width / 2, canvas.Bounds.Height / 2), window)!.Value;
            window.MouseDown(at, Avalonia.Input.MouseButton.Left); window.MouseUp(at, Avalonia.Input.MouseButton.Left);
            Assert.Equal(0, toolbar.Opacity);
            Press(Avalonia.Input.Key.Tab);
            Assert.NotSame(canvas, Focused());
            Assert.Equal(1, toolbar.Opacity);

            // A menu keeps its keys, which pass the viewer on their way: with the More menu open, Esc is the menu's and
            // leaves neither full screen nor the viewer.
            var more = viewer.FindControl<DaisyButton>("MoreButton")!;
            var left = 0;
            viewer.BackRequested += () => left++;
            more.Flyout!.ShowAt(more);
            Assert.True(more.Flyout.IsOpen);
            Press(Avalonia.Input.Key.Escape);
            Assert.Equal((WindowState.FullScreen, 0), (window.WindowState, left));
            more.Flyout.Hide();
            Press(Avalonia.Input.Key.F11);
        }
        finally { viewer.Dispose(); window.Close(); }
    }

    [AvaloniaFact]
    public async Task AnAutoHiddenToolbarHidesWhenTheFocusLeavesItAndStaysForTheViewOptions()
    {
        var auto = PhotosSettings.AutoHideToolbar;
        PhotosSettings.AutoHideToolbar = true;
        var item = new PhotoItem(Media("photo.png"));
        var viewer = new ViewerView();
        // A control outside the viewer, as the side bar and the title bar are in the app.
        var outside = new Button { Content = "Outside" };
        DockPanel.SetDock(outside, Dock.Top);
        var window = new Window { Content = new DockPanel { Children = { outside, viewer } }, Width = 900, Height = 700 };
        try
        {
            window.Show();
            await viewer.OpenAsync(item, [item]);
            window.UpdateLayout();
            var canvas = viewer.FindControl<PhotoCanvas>("Canvas")!;
            var toolbar = viewer.FindControl<Grid>("Toolbar")!;
            await WaitUntilAsync(() => window.FocusManager!.GetFocusedElement() == canvas && toolbar.Opacity == 0);

            // The keyboard shows the toolbar when it reaches one of its buttons, and the toolbar hides again when the
            // focus goes on to a control outside the viewer; it stayed until the pointer moved.
            viewer.FindControl<DaisyButton>("MoreButton")!.Focus(Avalonia.Input.NavigationMethod.Tab);
            Assert.Equal(1, toolbar.Opacity);
            outside.Focus(Avalonia.Input.NavigationMethod.Tab);
            await WaitUntilAsync(() => toolbar.Opacity == 0);

            // The button in the title bar asks for the view options. It takes the focus on the way, which starts the
            // hiding, and the toolbar it had just shown went again.
            canvas.Focus();
            outside.Focus();
            viewer.ShowViewOptions();
            Assert.Equal(1, toolbar.Opacity);
            await Task.Delay(600, TestContext.Current.CancellationToken);
            Assert.Equal(1, toolbar.Opacity);
            Assert.True(viewer.FindControl<Border>("SidePanel")!.IsVisible);
        }
        finally { PhotosSettings.AutoHideToolbar = auto; viewer.Dispose(); window.Close(); }
    }

    [AvaloniaFact]
    public async Task TheArrowKeysGoOnFromAVideoThatDoesNotPlay()
    {
        if (!VideoPlayer.CanPlay) return;
        var video = new PhotoItem(Fresh("photo.png", "not-a-video.mp4"));
        var photo = new PhotoItem(Media("photo.png"));
        var viewer = new ViewerView();
        var window = new Window { Content = viewer, Width = 900, Height = 700 };
        try
        {
            window.Show();
            await viewer.OpenAsync(video, [video, photo]);
            var player = viewer.FindControl<VideoPlayer>("Video")!;
            // The player gives up on the broken file only after the media backend tried to open it, which took
            // more than five seconds on a slow CI runner.
            await WaitUntilAsync(() => !player.IsPlayable, seconds: 20);
            // The arrow keys jump through a video that plays; here they did nothing, with no video to jump through.
            viewer.FindControl<PhotoCanvas>("Canvas")!.Focus();
            window.KeyPress(Avalonia.Input.Key.Right, Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.ArrowRight, null);
            await WaitUntilAsync(() => viewer is { Current: var current, IsBusy: false } && current == photo);
        }
        finally { viewer.Dispose(); window.Close(); }
    }

    [AvaloniaFact]
    public async Task TheKeyboardGoesThroughTheSideBarTheHomePageAndTheAlbums()
    {
        var names = Enumerable.Range(0, 40).Select(index => ($"p{index:000}.png", "photo.png")).ToArray();
        await using var gallery = await GalleryWindow.ShowAsync(names);
        var (shell, window) = (gallery.Shell, gallery.Window);
        for (var index = 0; index < 60; index++) gallery.Library.CreateAlbum($"Album {index:00}", gallery.Library.Items.Take(1));
        window.Height = 700;
        object? Focused() => window.FocusManager!.GetFocusedElement();
        string Id() => Focused() is Control control ? AutomationProperties.GetAutomationId(control) ?? "" : "";
        string Name() => Focused() is Control control ? AutomationProperties.GetName(control) ?? "" : "";
        void Press(Avalonia.Input.Key key, bool ctrl = false)
        {
            window.KeyPress(key, ctrl ? Avalonia.Input.RawInputModifiers.Control : Avalonia.Input.RawInputModifiers.None, Avalonia.Input.PhysicalKey.None, null);
            window.UpdateLayout();
        }
        void OnScreen(ScrollViewer scroller)
        {
            var control = Assert.IsAssignableFrom<Control>(Focused());
            var top = control.TranslatePoint(default, scroller)!.Value.Y;
            Assert.InRange(top, -1, scroller.Viewport.Height - control.Bounds.Height + 1);
        }
        DaisyButton Rail(string tag) => shell.GetVisualDescendants().OfType<DaisyButton>().Single(button => button.Tag as string == tag);

        // The arrow keys move along the side bar, which only Tab did before.
        Invoke(Rail("Home")); Rail("Home").Focus(); window.UpdateLayout();
        Press(Avalonia.Input.Key.Down);
        Assert.Same(Rail("Gallery"), Focused());
        Press(Avalonia.Input.Key.Up);
        Assert.Same(Rail("Home"), Focused());
        // The side bar is one tab stop: Tab leaves it instead of going through its six buttons.
        Press(Avalonia.Input.Key.Tab);
        var rail = shell.FindControl<Border>("NavigationRail")!;
        Assert.False(Focused() is Visual left && rail.IsVisualAncestorOf(left));
        Rail("Home").Focus();

        // On the home page Page Down did nothing from the side bar and left the focus above the screen from a card.
        var home = shell.FindControl<ScrollViewer>("HomeScroll")!;
        Press(Avalonia.Input.Key.PageDown);
        Assert.True(home.Offset.Y > 0);
        OnScreen(home);
        Press(Avalonia.Input.Key.Home, ctrl: true);
        Assert.Equal(0, home.Offset.Y);
        OnScreen(home);
        // The arrow keys went nowhere from a card.
        var card = shell.FindControl<StackPanel>("Home")!.GetVisualDescendants().OfType<PhotoCard>().First();
        card.Focus();
        Press(Avalonia.Input.Key.Right);
        Assert.IsType<PhotoCard>(Focused());
        Assert.NotSame(card, Focused());
        Press(Avalonia.Input.Key.Down); Press(Avalonia.Input.Key.Down);
        OnScreen(home);
        Press(Avalonia.Input.Key.End, ctrl: true);
        Assert.Equal(home.Extent.Height - home.Viewport.Height, home.Offset.Y, 1);
        OnScreen(home);

        // On the album page a move down handed the focus to the search box, which then took every key.
        Invoke(Rail("Albums")); window.UpdateLayout();
        // Without any focus an arrow key focuses the first card on the screen, not the one after it.
        // The home page card that had the focus hid with its page, which leaves no focus.
        Assert.Null(window.FocusManager!.GetFocusedElement());
        Press(Avalonia.Input.Key.Right);
        Assert.StartsWith("Album 00", Name());
        Rail("Albums").Focus();
        var albums = shell.FindControl<ListBox>("Collections")!.GetVisualDescendants().OfType<ScrollViewer>().First();
        Press(Avalonia.Input.Key.PageDown);
        Assert.True(albums.Offset.Y > 0);
        Assert.IsType<PhotoCard>(Focused());
        OnScreen(albums);
        Press(Avalonia.Input.Key.Home, ctrl: true);
        Assert.Equal(("Album 00", 0d), (Name().Split(" · ")[0], albums.Offset.Y));
        Press(Avalonia.Input.Key.Right);
        Assert.StartsWith("Album 01", Name());
        Press(Avalonia.Input.Key.Down);
        var perRow = int.Parse(Name().Split(" · ")[0][6..]) - 1;
        Assert.True(perRow > 1, $"{perRow} cards a row");
        Assert.StartsWith("Photos.Collection.", Id());
        Press(Avalonia.Input.Key.End);
        Assert.Equal($"Album {2 * perRow - 1:00}", Name().Split(" · ")[0]);
        Press(Avalonia.Input.Key.PageDown); Press(Avalonia.Input.Key.PageDown);
        OnScreen(albums);
        Press(Avalonia.Input.Key.End, ctrl: true);
        Assert.StartsWith("Album 59", Name());
        OnScreen(albums);

        // Enter in the search box goes to the first card on the screen, and Tab enters the side bar at the open page.
        var search = shell.FindControl<TextBox>("Search")!;
        search.Focus();
        Press(Avalonia.Input.Key.Enter);
        Assert.IsType<PhotoCard>(Focused());
        OnScreen(albums);
        search.Focus();
        Press(Avalonia.Input.Key.Tab);
        Assert.Same(Rail("Albums"), Focused());
        Invoke(Rail("Home")); window.UpdateLayout();
        search.Focus();
        Press(Avalonia.Input.Key.Down);
        Assert.True(Focused() is Visual first && shell.FindControl<StackPanel>("Home")!.IsVisualAncestorOf(first));
    }

    private static void Invoke(Control control) =>
        Assert.IsAssignableFrom<IInvokeProvider>(ControlAutomationPeer.CreatePeerForElement(control)).Invoke();

    /// <summary>The app on its gallery page, over a library folder with copies of the media files.</summary>
    private sealed class GalleryWindow : IAsyncDisposable
    {
        private readonly string _previousState = PhotosSettings.StateDirectory;
        private readonly PhotoLibrary _library = new();
        public PhotoLibrary Library => _library;
        public string Folder { get; }
        public PhotosShell Shell { get; }
        public Window Window { get; }

        private GalleryWindow((string Name, string Source)[] files)
        {
            var root = Path.Combine(Path.GetTempPath(), "flowery-photos-tests", Guid.NewGuid().ToString("N"));
            Folder = Path.Combine(root, "library");
            Directory.CreateDirectory(Folder);
            foreach (var (name, source) in files) File.Copy(Media(source), Path.Combine(Folder, name));
            PhotosSettings.Initialize(root);
            PhotosSettings.SaveFolders([Folder]);
            _library.Initialize(Dispatcher.UIThread);
            Shell = new PhotosShell(_library);
            Window = new Window { Content = Shell, Width = 1400, Height = 1100 };
        }

        public static async Task<GalleryWindow> ShowAsync(params (string Name, string Source)[] files)
        {
            var gallery = new GalleryWindow(files);
            await gallery._library.RescanAsync();
            gallery.Window.Show(); gallery.Window.UpdateLayout();
            Invoke(gallery.Shell.GetVisualDescendants().OfType<DaisyButton>().Single(button => button.Tag as string == "Gallery"));
            gallery.Window.UpdateLayout();
            return gallery;
        }

        public async ValueTask DisposeAsync()
        {
            Window.Close(); Shell.Dispose();
            await _library.DisposeAsync();
            PhotosSettings.Initialize(_previousState);
        }
    }

    private static async Task WaitUntilAsync(Func<bool> condition, int seconds = 5)
    {
        for (var waited = 0; !condition(); waited += 20)
        {
            Assert.True(waited < seconds * 1000, $"The condition did not come true within {seconds} seconds.");
            await Task.Delay(20, TestContext.Current.CancellationToken);
        }
    }

    /// <summary>
    /// Headless input carries the time the test sends it, not the time a user clicked, so work between the two clicks
    /// of a double click can push the second past the double-click time of half a second on a slow runner; the second
    /// click then counts as one of its own. Until the returned scope ends, the double-click time is ten seconds.
    /// </summary>
    private static IDisposable LongDoubleClickTime()
    {
        // Avalonia reads the time from AvaloniaLocator at every click. The locator is private API: it is hidden in the
        // reference assembly and public in the one that runs.
        var locatorType = typeof(AvaloniaObject).Assembly.GetType("Avalonia.AvaloniaLocator", throwOnError: true)!;
        var locator = locatorType.GetProperty("CurrentMutable")!.GetValue(null)!;
        var registry = (Dictionary<Type, Func<object?>>)locatorType
            .GetField("_registry", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(locator)!;
        registry.TryGetValue(typeof(IPlatformSettings), out var original);
        var getService = locatorType.GetMethod("GetService", [typeof(Type)])!;
        var settings = DispatchProxy.Create<IPlatformSettings, LongDoubleClickSettings>();
        var proxy = (LongDoubleClickSettings)(object)settings;
        proxy.Inner = (IPlatformSettings)getService.Invoke(locator, [typeof(IPlatformSettings)])!;
        var scope = new PlatformSettingsScope(registry, original);
        registry[typeof(IPlatformSettings)] = proxy.Self;
        // The resolver Avalonia reads must serve the settings; another scope in between would make this a silent no-op.
        var current = locatorType.GetProperty("Current")!.GetValue(null)!;
        if (!ReferenceEquals(getService.Invoke(current, [typeof(IPlatformSettings)]), settings))
        {
            scope.Dispose();
            Assert.Fail("Avalonia does not read the platform settings of AvaloniaLocator.CurrentMutable.");
        }
        return scope;
    }

    // Avalonia marks IPlatformSettings as not implementable by user code; a proxy made at run time forwards it.
    public class LongDoubleClickSettings : DispatchProxy
    {
        public IPlatformSettings? Inner { get; set; }

        public object? Self() => this;

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
            targetMethod!.Name == nameof(IPlatformSettings.GetDoubleTapTime)
                ? TimeSpan.FromSeconds(10)
                : targetMethod.Invoke(Inner, args);
    }

    private sealed class PlatformSettingsScope(Dictionary<Type, Func<object?>> registry, Func<object?>? original) : IDisposable
    {
        public void Dispose()
        {
            if (original is null) registry.Remove(typeof(IPlatformSettings));
            else registry[typeof(IPlatformSettings)] = original;
        }
    }

    [Fact]
    public async Task TruncatedVideoGivesNoMetadata()
    {
        var path = Path.Combine(Path.GetTempPath(), $"flowery-truncated-{Guid.NewGuid():N}.mp4");
        try
        {
            var bytes = await File.ReadAllBytesAsync(Media("clip.mp4"), TestContext.Current.CancellationToken);
            await File.WriteAllBytesAsync(path, bytes[..(bytes.Length / 2)], TestContext.Current.CancellationToken);

            Assert.Null(await ImageMetadataReader.ProbeAsync(path));
        }
        finally { File.Delete(path); }
    }
}
