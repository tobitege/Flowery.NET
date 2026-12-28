<!-- markdownlint-disable MD022 MD024 -->
# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [4.2.1] - 2026-12-28

### Changed

- Updated SkiaSharp and its Linux and WebAssembly native libraries together to 4.159.0. Dependabot groups future updates to these packages (#196).
- Updated HarfBuzzSharp's WebAssembly native library to 15.0.0.100 (#191).
- The main release workflow builds macOS Gallery downloads on request (#190).
- Updated the GitHub release action to 3.1.1 (#195).

## [4.2.0] - 2026-12-22

### Added

- Photos app: videos. The library takes MP4, MOV, MKV and WebM files next to photos; the gallery shows a still with a play mark and the length, and the file type filter has a Videos entry (Other formats now means other photo formats). On Windows the viewer plays a video with the Windows media player, which brings the installed codecs and the sound, with play and pause, a position bar, the time and mute; a click on the video or Space plays or pauses it, and M mutes it. A loop button in the viewer lets videos start over at the end, in the viewer and in thumbnails, and the app keeps the choice. A video zooms and pans while it plays like a photo, with the zoom buttons and slider of the status bar, the keys, the wheel and dragging. As in a media player, a double click or Enter takes a video to full screen and back and leaves it playing or paused as it was, at the same place, and Enter also leaves full screen for a photo; before, only Esc did. In the viewer on Windows the left and right arrow keys jump ten seconds back or forward in a video, and Page Up and Page Down go to the previous or next file; a video that does not play keeps the arrow keys for the previous and next file; in the gallery the arrow keys still go from thumbnail to thumbnail. On Linux and macOS the viewer shows the still, taken with ffmpeg when it is installed, and opens the video in the default player. Videos are not edited, used as wallpaper or shown in a slideshow; a slideshow skips them. The import dialog offers photos and videos.
- Photos app: videos play in the gallery on Windows. A click plays a video in its thumbnail and another click pauses it, in up to ten thumbnails at once, each with its own player and a small bar with stop, which ends the video and shows the still again, play and pause, the position, the time where there is room, and the sound; one more stops the one that started first. A button in the gallery's header, shown when the gallery has videos, silences every video that plays in a thumbnail and the ones that start later, and the app keeps the choice. A double click or Enter opens a video in the viewer in full screen, and while the pointer is over a video two small buttons open it in the viewer or in full screen. The file name of a gallery thumbnail shows in its bottom row while the pointer is over it, next to those buttons, instead of in a tooltip. A video that plays in a thumbnail plays on when the gallery builds its rows anew, for example when a scan of the library ends or another file is deleted, and stops before its own file is deleted.
- Photos app: videos on a network drive. The app never waits for the Windows player, so it keeps answering while a video opens, even while the gallery still reads stills from a network drive. The player reads a video through its file URI rather than the Windows shell, which the folder dialog of Browse… keeps busy for up to twenty seconds on a network drive; a video clicked in that time starts at once instead of when the shell is free. The stills come from the same player, a second into the video or a third into a shorter one, instead of the shell's thumbnails, so after Browse… they appear at once as well. A gallery thumbnail that takes longer than a moment says "Waiting…" while it waits for its turn and shows a loading spinner while its file is read, for example the first still Windows takes from a video.
- Photos app: animated GIF and WebP files play in the viewer, with the frame times and repeat count of the file. Editing, the before/after comparison and an edit that is not yet saved show the first frame, which is the one the editor changes and saves. The information panel gives the number of frames and the length.
- Photos app: metadata from more formats, read from the file headers on every system. Videos give their size (turned upright for phone videos), length, frame rate, codec, recording date, camera and GPS position, from the QuickTime atoms of MP4 and MOV (including the Apple and Android location and date tags) and the segment info and tracks of MKV and WebM, which are read from the first 64 KB of the file and further only when the track list comes later. PNG, WebP, HEIC and AVIF photos give the EXIF date, camera, exposure and GPS position that only JPEG gave before, so they sort by the date they were taken. The library reads photos it stored before this version again once. The information panel shows the length and the video codec and frame rate.
- Photos app: Ctrl+wheel, Ctrl+Plus and Ctrl+Minus size the thumbnails on every page, from 50 pixels up to the window height: the rows of the gallery, the photos on the home page and the album and folder cards, which follow the gallery's thumbnail size. The home page photos and the cards keep their size instead of stretching to the row, so every step shows; at the default size they look as before.
- Photos app: thumbnails are kept in a cache in the app's data folder, so after the first time they come from there instead of their files, also after a restart; that matters most for videos and for files on a network drive. The cache keeps up to 512 MB and lets the least recently used thumbnails go first, checked after the first new thumbnail of a session and after every 64 MB written; a cached thumbnail that no longer decodes, for example one a crash cut short, is made again from its file; thumbnails are stored as WebP instead of PNG. Videos get eight places of their own for their stills next to the four for photos, so photos no longer wait behind slow videos, and the thumbnails on the screen load first, from the top, before the ones above or below it.
- Photos app: Browse…, the first button on the home page, opens the gallery with one folder without adding it to the library: its photos and videos, and those of its subfolders when the library includes subfolders. Search, filters, sorting, the viewer, favorites and deleting work as in the library, and a copy saved from the viewer appears in it. A folder the library already reads shows its library photos. Photos reads other folders on demand. The status bar shows the progress while a folder is read, and a place that is not a folder on a drive, such as a Windows library, gets a message.
- Photos app: sorted by name, a bar of first letters beside the gallery, 0–9, A to Z, Ä, Ö, Ü and # for anything else, puts the row of the first file with a letter at the top and focuses it; letters that no file starts with are dimmed. The bar is one tab stop with the up and down arrow keys going along it, and in a short window it shrinks as a whole. Options in the view options hide the bar or only its digits or its umlauts; without their own entries, names that start with a digit go to # and those with an umlaut to its base letter.

- The **Refresh** button in Flowery Photos is available on Home, Gallery, Favorites, Albums, and Folders, including open albums and folders. Refresh in a folder view reads only that folder. If a folder cannot be read, Photos keeps its last successful results and shows an error.
- **Watch this folder** replaces automatic updates across the library. It is off by default and watches only the open folder. Use **Refresh** in library-wide views to pick up external changes. Photos updates the open folder even while files keep arriving. If the watcher stops, **Folder options** shows the error. Select **Refresh** after the folder is available again to restart watching. The watch sort defaults to capture date, newest first, and uses the modified date for files without a capture date. Choose whether to keep the current row in view or show the newest arrival.
- **Hide folder** hides media from that folder and its subfolders in Recent, Gallery, Favorites, albums, and library-wide slideshows. Photos uses the resolved folder path, including when a link points to that folder. Open a hidden folder directly to view its media. Folder cards show a generic icon and a **Hidden** badge. Set an optional badge label of up to 100 characters under **Settings → Library**. Running Photos windows share the markings. If the settings cannot be read, Photos holds back media previews until the settings are available.
- Hover over the file name in the Photos viewer's status bar to see the full path of its containing folder.

### Changed

- Photos app: every page scrolls with full scrollbars that stay, with their arrows, instead of a thin line that widens only under the pointer; in a gallery of hundreds of photos the thumb is easy to grab and drag. The gallery's date timeline, which made scrolling through many photos jumpy, is off by default and comes back with an option in the view options, and the date in the header shows the month and year of the topmost photo on the screen instead of its day.
- Photos app: the gallery, the album and folder pages, the home page and the side bar work from the keyboard throughout. In the gallery and on the album and folder pages the arrow keys go from thumbnail or card to thumbnail or card, Page Up and Page Down a screen up or down, Home and End to the start and end of the row, and Ctrl with Home, End, Page Up or Page Down to the first and last one; on the home page the arrow keys go to the nearest card or button in their direction, and the page keys scroll and take the focus along; in the side bar the up and down arrow keys go from button to button. The page keys also work while the side bar has the focus, and the settings list them. Before, a move down in the gallery or on the album and folder pages handed the focus to the search box, which then took every key; Page Down, also right after coming back from the viewer, scrolled the focused thumbnail away and left no focus; the arrow keys did nothing on the home page and in the side bar, and with the focus in the side bar no key scrolled a page. Shift with these keys selects from thumbnail to thumbnail in the gallery and lets go again on the way back, Delete takes the thumbnail the keyboard has the focus on when nothing is selected, and the focus then goes to the thumbnail that takes its place; the question before one file is deleted names the file, P plays a video in its thumbnail and Esc ends it, and Down or Enter in the search box goes to the first result. The shortcuts, such as Ctrl+A, Ctrl+F and F5, also work while nothing has the focus, as right after a page opens, and the side bar is one tab stop, entered at the open page. Screen readers name a row with a single thumbnail "1 item" instead of "1 items".
- Photos app: the viewer takes its keys wherever the focus is. An arrow that was clicked in full screen hides with the other controls after three seconds, and Esc closes the side panel together with the control that had the focus; after either, no key worked until a click, not even Esc. The focus now goes back to the picture, and the keys also work from the side bar. In full screen, or with the toolbar hidden, the controls show when Tab reaches one and stay while the focus is on it; Tab went to buttons nobody could see. Space on a button presses the button, as Enter does; with a video it played or paused instead. A menu or an open list keeps its keys: Esc in the More menu left full screen or the viewer instead of closing the menu, and in full screen Enter on one of its entries left full screen.
- `DaisyRange`: the track on either side of the thumb is no tab stop, in any theme or template; Tab stopped three times at every slider, at the slider itself and at both halves of its track. Screen readers still reach the halves as Increase and Decrease.
- Photos app: in full screen the viewer hides the toolbar, the status bar, the arrows and the video controls after three seconds without a pointer move; any move shows them again, and they stay while the pointer is on one of them. Before, the arrows and the video controls stayed, and the toolbar and status bar stayed while the pointer was near the top or bottom edge.
- Photos app: turning in the viewer, with the new Rotate left button next to Rotate right, R, Shift+R or the More menu, turns only the view of a photo, an animation or a video. It is not an edit: nothing asks to be saved, and the next photo shows upright. Opening the editor takes the turn over as an edit, which can be undone and saved; in the editor a turn is an edit as before.
- Photos app: texts that cover videos too say so: the library counts on the home page and in the settings ("photos and videos"), the scan ("Looking for media…"), the search box, the drop hint, the welcome and empty pages, the import button and its message, the delete and remove-folder questions, and the shortcut list.
- Photos app: the file name in the viewer's status bar uses the room the other entries leave instead of stopping at 260 pixels; when less than 200 pixels would remain, the other entries move below it and wrap onto as many lines as they need.
- Updated all Avalonia packages to 12.2.2 across the library, Flowery.NET.Skia, FlowKanban, the Gallery platforms, Flowery Photos, the Kiosk app and the test projects (initial 12.2.0 update: #155, #162, #170; 12.2.1: #174; 12.2.2: #181). The library packages now require Avalonia 12.2.2. Updated `ProTest.Avalonia.Headless.XUnit.v4` to 12.2.2 to match Avalonia (initial 12.2.0 update: #157, #171; 12.2.1: #176; 12.2.2: #182).
- Updated Svg.Skia to 6.0.0 for `DaisyPatternedCard` patterns. The default build now uses SkiaSharp 4.151.1 and HarfBuzzSharp 14.4.0 with matching native libraries on Linux and WebAssembly.
- `FloweryComponentSidebar`: the theme dropdown has the automation id `FlowerySidebar_Theme`, like the search box. Since Avalonia 12.2 Android's accessibility tree names every dropdown `android.widget.Spinner`, so UI tests find it by that id; the Android check of the CI does.
- `DaisyBackdrop`: `BackdropEffect` and `BackdropEffectProperty` hide the `Visual.BackdropEffect` that Avalonia 12.2 added. On a `DaisyBackdrop`, in XAML and in code, `BackdropEffect` stays the animated effect of the theme's backdrop; Avalonia's effect is reached through `Visual.BackdropEffectProperty`.
- Updated `Microsoft.Extensions.DependencyInjection.Abstractions` to 11.0.0 in Flowery.Capture.NET (#164).
- Updated `Microsoft.NET.Test.Sdk` to 18.12.0 and `coverlet.collector` to 10.1.1 (#163, #166).
- Flowery Photos' Debug build references YamlDotNet 18.1.2 for the Chrome DevTools, which ask for 16.3.0 with a high-severity advisory (GHSA-r5w3-c3gf-w53h). Release builds do not contain the DevTools.
- The library, FlowKanban, the Gallery (desktop, Android, iOS) and Flowery Photos are version 4.2.0.

### Fixed

- The **More options** menu in the Photos viewer displays its entries on the first click and when you reopen it.
- Photos recognizes a saved hidden-folder mark through a symbolic link before it scans the folder.
- `DaisyGlass`: the captured backdrop clips a `ContentPresenter` or `ExperimentalAcrylicBorder` with `ClipToBounds` to its rounded corners, as Avalonia 12.2 draws it; the glass showed their square corners behind it.

## [4.0.0] - 2026-11-06

### Breaking Changes

- Flowery.NET no longer depends on `Avalonia.Skia`; the live glass blur moved to Flowery.NET.Skia. SkiaSharp comes in only through Svg.Skia, which draws the pattern assets of `DaisyPatternedCard` (see Changed); a build of Flowery.NET with `-p:FlowerySvgPatterns=false` leaves it out. Without Flowery.NET.Skia, a glass with `BlurMode=SkiaSharp` uses the bitmap capture blur, and the liquid-glass optics are not drawn. Apps that use the live blur add the package and call `FlowerySkia.Register()`; apps that use SkiaSharp themselves reference it directly. The unused public types `SkiaBackdropBlurDrawOperation` and `SkiaBlurHelper` are removed. The fallback logs a warning once, and the README describes the upgrade. A glass picks up a renderer registered after it was created when it enters the visual tree, and a glass already in the tree follows a new renderer or `DaisyGlassLiveRenderer.Register(null)`, which removes the renderer, at once. This release is 4.0.0 because of this change.
- `DaisyGlass`: the template part `PART_BackdropBlurPanel` is a `Canvas` instead of a `Panel`, so the captured backdrop, which reaches past the glass by the blur padding, no longer widens a glass without a size of its own. App styles that select it as `Panel#PART_BackdropBlurPanel` no longer match; select `Canvas#PART_BackdropBlurPanel` or `:is(Panel)#PART_BackdropBlurPanel`.
- `DaisyButtonGroup`: groups with `AutoSelect` are one tab stop and select with the arrow keys. Tab no longer stops at each segment, and an arrow key selects without a click, so it raises `SelectionChanged` but no `Click`, `Command` or `ItemSelected`; apps that follow the selection through clicks listen to `SelectionChanged` or bind `SelectedIndex`.
- `DaisyScheduler`: the theme token `DaisySchedulerPlannerPixelsPerMinute` is removed; `DaisySchedulerTimelineMinimumHourWidth` now defaults to 0 and only raises the computed minimum of the Timeline.
- `DaisyScheduler`: the template has a `DaisySchedulerToolbar` as `PART_Toolbar`; the parts `PART_Views`, `PART_CustomButtons` and `PART_Date` and the tokens `DaisySchedulerToolbarItemMargin` and `DaisySchedulerViewButtonsMargin` are gone, and the token `DaisySchedulerToolbarIconSize` is new. The toolbar tooltips open below their buttons: a tooltip at the pointer keeps the scaling of the monitor it first opened on (Avalonia 12.1.4) and cut its text on a monitor with another scaling.
- `DaisyPatternedCard`: `PatternMode` defaults to `SvgAsset` instead of `Tiled`, so cards without a `PatternMode` draw the SVG pattern assets instead of the generated tiles of 3.x; `PatternMode="Tiled"` keeps the old look (see Changed).

### Added

#### Glass

- `Flowery.NET.Skia`: a new package with the SkiaSharp effects of the glass controls, the live backdrop blur (`BlurMode=SkiaSharp`) with its liquid-glass optics. Register it once at startup with `FlowerySkia.Register()` or `UseFlowerySkia()` on the `AppBuilder`. `DaisyGlassLiveRenderer` is the extension point in Flowery.NET that the package implements; `DaisyGlass.EffectiveBlurMode` reports the blur mode in use. The release publishes the package next to Flowery.NET, and the library zip holds its DLL.
- `DaisyGlassSurface`: puts a standard control on glass that blurs whatever lies behind it, without a glass subclass per control. While `DaisyGlassSurface.IsEnabled` is true, a `DaisyGlass` named `PART_Glass` in the template of the control gets the glass settings of the control, the attached properties `EnableBackdropBlur`, `BlurMode`, `Blur`, `Saturation`, `Opacity`, `Tint`, `TintOpacity`, `ReflectDegree`, `ReflectOpacity`, `Depth`, `Curvature`, `Bend`, `Dispersion`, `Refraction`, `Bezel`, `Zoom`, `RimSaturation`, `Fill`, `Gradient`, `FillOpacity`, `Pattern`, `PatternColor`, `PatternOpacity`, `Background` and `BackgroundOpacity`. A setting that is not set keeps the value of the glass theme. A template without its own glass gets one behind its surface part (`PartName`, else `PART_Background`, `Background`, `PART_Surface`, `PART_SelectedContainer` or `PART_SolidBackground`), which follows the corner radius, margin, alignment, size, visibility and grid cell of the surface; the surface turns transparent unless `ClearSurface` is off, and turning the glass off removes it again. `FollowForeground` lets the text, placeholder, floating label and icons of a field follow `Foreground`; `ColorOpacity` and `TextShadowOpacity` set the variant tint and the text shadow of the glass themes. `GetGlass` returns the glass in use.
  - Every input control works with `IsEnabled` alone: `DaisyInput`, `DaisyTextArea`, `DaisyPasswordBox`, `DaisyMaskInput`, `DaisyNumericUpDown`, `DaisySelect`, `DaisyCalendarDatePicker`, `DaisyFileInput` and `DaisyTagPicker` get a glass under their field, whose template now has a `Panel` around it, and `DaisyOtpInput` passes the switch and the glass settings on to each digit box. An inserted glass blurs its backdrop with `BlurMode=SkiaSharp` (`BitmapCapture` without Flowery.NET.Skia) unless the settings say otherwise.
  - The glass mode, `DaisyGlassSurface.GlobalEnabled`, puts all input controls on glass at once, with every theme, like the global neumorphic mode. It is an app style, so `IsEnabled="False"` on a control wins over it; `GlobalBlurMode` (default `SkiaSharp`) sets the blur mode of every glass the behavior inserts, and `GlobalChanged` reports changes. A mode switched on before the app exists takes effect once `DaisyUITheme` loads or a theme is applied. While it is on, the theme manager puts `DaisyGlassTintColor` right after the palette as the `Base100` of the palette, computed again on every theme switch and when high contrast changes, so the glass takes the hue of the theme and the theme text on it keeps its contrast; a palette with its own tint, such as Glassy, keeps it. The docs give the measured cost of each blur mode on a page with 84 input controls. `FloweryComponentSidebar` offers the mode as a switch (`SidebarGlassModeItem`, `IsGlassModeEnabled`), which the Gallery shows next to the neumorphic selector.
- Glass themes for the standard controls, set with `Theme`, which switch the glass on: `DaisyGlassButtonTheme`, `DaisyGlassBadgeTheme`, `DaisyGlassInputTheme`, `DaisyGlassNavbarTheme`, `DaisyGlassModalTheme`, `DaisyGlassToggleTheme`, `DaisyGlassRangeTheme`, `DaisyGlassMenuTheme` and `DaisyGlassButtonGroupTheme`. By default they use `BlurMode=SkiaSharp`, which blurs the live backdrop on every frame, so moving content behind a control stays blurred.
  - Button: variants, styles, sizes, shapes and icons work as on every `DaisyButton`; the variant color tints the glass at `ColorOpacity` (0.35), and the default variant is clear glass that brightens on hover in the Default and Soft styles; Outline and Dash keep the dark hover fill of `DaisyButton`, so their light hover text stays readable.
  - Badge, navbar and modal tint the glass with their variant or background color at 0.45, 0.25 and 0.3; the navbar has no drop shadow and the modal dialog blurs the dimmed page behind it. The input theme keeps the `DaisyInput` templates and puts the glass behind their field; its text, placeholder, icons, caret and floating label follow `Foreground`, and the bindings to the parts of a template are released when the template changes.
  - Button group: a segmented control on a glass track whose segments share its width; a pill slides to the selected segment with a spring and squashes slightly while it moves, and in multiple selection each selected segment gets its own pill that fades in and out. The theme selects (`AutoSelect`) but selects no segment at first; the app sets or binds `SelectedIndex` for the first selection.
  - Range: a thin track, a progress in the variant color and a frosted glass pill as thumb that grows into a clear glass lens while the slider is dragged; with Flowery.NET.Skia the lens bends the track at its rim and magnifies it a little.
  - Toggle: a glass track that fills with the variant color when switched on (Success for the Default variant); its knob slides with a spring and stretches while it is pressed.
  - Menu: a hover and selection pill in the text color. Its docs show it in a popup with `ShouldUseOverlayLayer`, so the glass sees the window below.
  - A neumorphic shadow goes on the opaque border layer of glass buttons and badges, not on the translucent tint; glass button groups, ranges and toggles draw none, because it would show through their glass.
- Glass: `DaisyGlass` and every control on glass can color and texture the glass over the blurred backdrop. `GlassFill` (attached: `DaisyGlassSurface.Fill`) takes any brush, such as a linear, radial or conic gradient; `GlassGradient` (`Gradient`) selects a preset (`Aurora`, `Sunset`, `Ocean`, `Mint`, `Holo`, `Frost`) when no fill is set; `GlassFillOpacity` (`FillOpacity`, 0.6) sets their opacity. `GlassPattern` (`Pattern`) draws one of the `DaisyPatternedCard` patterns in `GlassPatternColor`, with `GlassPatternOpacity` (0.4) as the opacity of a typical stroke. `DaisyGlassGradients.CreateBrush` creates the preset brushes; the presets are plain ARGB stops so other Flowery ports can match them.
- Glass: animated backgrounds. `GlassBackground` on `DaisyGlass` (attached: `DaisyGlassSurface.Background`) takes a background with an `Effect` (`Plasma`, `Aurora`, `LiquidGold`, `LiquidColor`), a `Speed` and a `FrameRate`, drawn over the fill at `GlassBackgroundOpacity` (`BackgroundOpacity`, 0.6). `DaisyGlassGradientBackground` in Flowery.NET draws the effects with moving gradients; `DaisyGlassShaderBackground` in Flowery.NET.Skia draws them with SkSL shaders, at the same opacity, which includes the opacity of the glass and its parents. `LiquidColor` is molten metal like `LiquidGold` in the background's `EffectColor`, or, without one, in the accent color of the system, which it follows when the user changes it (the primary color of the theme where the system has none, which follows a theme switch; `GetEffectColor()` returns the color in use). The accent color is read once and again after such a change, not on every frame. The designer offers it with the accent color or a picked one (`DaisyGlassDesign.BackgroundColor`). Both derive from `DaisyGlassBackground` and draw through a `DaisyGlassAnimationLayer`, which shows a still frame with reduced motion and stops with high contrast. While it cannot move (a speed of 0, reduced motion or high contrast) or is scrolled out of view, the layer asks for no frames, and while an ancestor hides it, it looks again four times a second; a change to the background shows at once, also on a still frame. A background redraws `FrameRate` times per second (30 by default, 0 for every display frame) on any refresh rate, and each redraw includes the blur of its glass. Between two redraws it waits instead of asking for every display frame, so a rate well below the display rate also wakes the app less often: six animated glass buttons at 15 per second on a 60 Hz display (Release build) take about 13 % of one core instead of about 21 %; the glass docs give the cost and recommend region clipping (`CompositionOptions.UseRegionDirtyRectClipping`) for apps with animated content.
- Glass: refraction in the `SkiaSharp` mode. `GlassRefraction` (attached: `DaisyGlassSurface.Refraction`, 0 to 1, default 0) turns the frosted glass into a lens: an SkSL shader samples the blurred backdrop with a displacement from the distance to the rounded edge and a convex bezel profile, so the rim shows what lies beyond the edge, at 1 one bezel width beyond it. `GlassBezel` (`Bezel`, default 0.5) is the width of the curved rim as a share of half the shorter side, `GlassZoom` (`Zoom`, default 1) magnifies the whole surface, `GlassDispersion` also offsets red and blue of the bent backdrop at the rim, and `GlassRimSaturation` (`RimSaturation`, default 1) makes the colors there stronger. The backdrop snapshot reaches as far beyond the glass as the lens samples, a change there redraws the glass, and at the edge of the window the lens samples only what the snapshot holds. Without a lens the glass draws as before, without a shader; `BitmapCapture` draws no lens. `DaisyGlassDesign` and the designer's Glass tab carry the four settings.
- Glass: text contrast. Glass buttons and badges keep their text and icons readable over whatever lies behind the glass (`DaisyGlassSurface.TextContrast`, on by default). The glass measures the average color of its backdrop (`DaisyGlass.MeasureBackdropColor` and `BackdropColor`, in `BitmapCapture` and `SkiaSharp` mode); the control estimates the color behind the text from it with the glass tint, fill, animated background, the white top shine of the glass and the variant color, and keeps the text light, as glass reads with light text and the glass themes draw a dark shadow under it: a dark theme foreground becomes white, and a light one moves toward white, keeping its hue, until it has 3:1. Only where even white stays below 2.5:1, such as over a white backdrop, does the text move toward black until it has WCAG contrast (4.5:1, 3:1 for large text). Both include a reserve of 0.25 for the liquid-glass highlights, and the text switches between light and dark only 0.3 past 2.5:1, so a backdrop that wavers around it does not flip the text on every measurement. A translucent text color is checked as it renders and becomes opaque only when its alpha cannot reach the contrast. `DaisyGlassSurface.EffectiveForeground` is the brush in use; a `Foreground` set on the control is kept. Only glass with a tint layer over it, as in the glass button and badge themes, measures its backdrop; glass that shows app content, such as a navbar, menu or button group, measures nothing, whatever `TextContrast` says. A shared animated background is watched weakly, so it keeps no removed control alive. The measurement needs `EnableBackdropBlur=True` and is off with high contrast. In `SkiaSharp` mode a measurement reads a few pixels back from the GPU: after a change behind the glass at most about three times per second, otherwise at most once a second. `DaisyGlass.TopShineBrush` and `TopShineHeight` are the shine that the glass template draws and the contrast counts. `FloweryColorHelpers` has `GetRelativeLuminance`, `GetContrastRatio`, `EnsureContrast` and `Composite` for the WCAG calculation.
- `DaisyGlassDesigner`: a visual editor for a glass look.
  - A live preview on a colorful stage and tabs for presets, the preview button, the glass, the pattern, the fill (a preset or a linear, radial or conic gradient with two to five colors) and the animated background, which lies over the fill; the Fill and Animation tabs sit next to each other and say so. The preview is a `DaisyButton` with `DaisyGlassButtonTheme`; its text, variant, style, size and shape (`PreviewText`, `PreviewVariant` and the others) are preview options, not part of the design. A square or circle preview grows until the whole text fits inside the shape, a block preview takes the width of the stage, and each preset tile shows the shape of its button. The text of the preview has its own field above the tabs, and Open, Save and Reset sit next to the tabs, so they are at hand on every tab. Open and Save use the file dialog of the platform and read and write the design as a JSON file; `SaveAsync` and `LoadAsync` do the same with any stream. A `?` button next to them explains in a glass dialog how to use a design, as code or as a JSON file loaded at run time, and opens the docs, which describe both, with the steps for Visual Studio. The Fill tab offers ten palettes that set the colors of a gradient, which stay editable.
  - It writes the design as XAML or C# with the attached properties of `DaisyGlassSurface`, or as JSON, imports JSON, and reads from or applies to any control on glass.
  - Embed it, or open it over the app with `ShowOverlayAsync` or `EditAsync`, which use the overlay layer and so work on every platform. `EditAsync` writes only what the user changed on a control on glass, so its styles and glass theme keep applying to the rest, and the whole design on a control not on glass yet; on a `DaisyButton` it takes the preview options from the button and leaves its text and look as they are. A preset also sets the preview button it was made for, such as Neutral for Midnight.
  - `DaisyGlassDesign` holds a glass look as plain values for apps that store or apply designs without the editor: tint, blur, the optics, the fill with its stops (`DaisyGlassFillStop`), the pattern, the animated background, and the variant color, text shadow and text contrast of glass buttons and badges. `ApplyTo` and `FromControl` work on every control on glass, such as a button, badge, menu, card or input. `FromJson` rejects unknown enum values, empty fill stops and numbers out of range with a `JsonException`. A fill or background the design cannot describe, such as a gradient with another geometry, opacity, transform or spread, reads as `Keep`, so editing a control leaves it as it is.
  - `DaisyGlassLiveRenderer.CreateShaderBackground()`, `SupportsShaderBackground` and `IsShaderBackground()` let the designer offer shader backgrounds while Flowery.NET.Skia is registered.
  - `Size` sets the size of its text, tiles and swatches; like the other controls, it follows the global size and, inside `FloweryScaleManager.EnableScaling`, the scale factor. `DaisyGlassDesign.FromControl` clamps each value to the range the designer can load, so a design read from a control saves as JSON that loads again.
  - The labels are translated into the 12 languages of the library; the Gallery shows the designer in a Glass Designer section.
- Glassy: a dark theme made for the glass themes, with navy bases, a system-like blue, green and red, and WCAG contrast for the text on its colors. The new resource `DaisyGlassTintColor` (white by default) is the tint of the glass themes, `DaisyGlass`, and the glass cards; Glassy sets it to navy, and its backdrop is a violet and blue wave. The theme name is translated into the 12 languages.

#### Fonts

- `Flowery.NET.Skia`: `SafeEmbeddedFontCollection`, in place of `EmbeddedFontCollection`, and `WithSafeInterFont()`, in place of `WithInterFont()`, for apps that run optimized code: published with ReadyToRun or NativeAOT, or with the font code made hot by the JIT. When a font has no face for a requested weight or style, Avalonia makes a bold or oblique stand-in from bytes it reads through a Skia stream that it neither disposes nor keeps alive (`SkiaTypeface.TryGetStream`), so optimized code can finalize the stream during the read and the app ends with an access violation. These collections read the bytes themselves and make the stand-ins as Avalonia.Skia does.

#### Themes

- Theme backdrop: a theme can define a backdrop for the app, the brush `DaisyBackdropBrush` (a color, a gradient, a drawing or an `ImageBrush`, also from `avares://`) and an optional animated `DaisyBackdropEffect` (a `DaisyGlassBackground`). `DaisyBackdrop` draws both as the lowest layer of a window, under its content, and switches with the theme; its effect shows a still frame with reduced motion and hides with high contrast, where the backdrop is the plain contrast background. An app that wants only the brush uses `Background="{DynamicResource DaisyBackdropBrush}"`. A theme without a backdrop of its own shows `Base100`, and in the glass mode soft glows in its primary and secondary color on `Base100`, like the Gallery header.
- `DaisyThemeManager.BackdropOverride`: a backdrop chosen at run time that replaces the backdrop of every theme and stays across theme switches, read and written as a short text an app saves next to the theme name: a color such as `#0B1B5E`, `image:` with a file path, `file:` or `avares://` URI, or `effect:` with an effect name such as `effect:Aurora`, which runs slower and at 20 frames per second behind a whole window. The library loads an image itself, decodes it at most 3840 pixels wide and scales it to fill the backdrop; an image that cannot be loaded leaves the backdrop of the theme. Text in none of these forms throws a `FormatException`; `BackdropOverrideChanged` reports changes.
- `DaisyThemeManager.BaseOverride` changes the base of any theme at run time, instead of palettes that differ only in their base colors. `Base100` takes the color, and light or dark follows from its luminance, with `IsCurrentThemeDark`, `IsDarkTheme` of the current theme and `RequestedThemeVariant`. `Base200`, `Base300` and `BaseContent` keep the contrast ratio and the side toward or away from the text that their own theme gives them, `BaseContent` at least 4.5:1, and the brushes derived from them follow. The text colors of the accents move to 4.5:1 against the new base, while the accent surfaces and the text on them stay. The glass tint follows the new base, also the tint of a theme that has its own, such as Glassy, and a theme backdrop made for a base of the other kind gives way to the default backdrop. The override stays across theme switches, also those of a `CustomThemeApplicator`; a change raises `BaseOverrideChanged` and `ThemeChanged`. `DaisyThemeSwap` still swaps between its two themes, and the card patterns pick their color by the theme as drawn. The derived colors, the glass tint of the glass mode and the backdrop share one dictionary right after the palette.
- `DaisyThemeManager.FindContrastGaps()` lists the color pairs of the active theme below the WCAG contrast as `DaisyContrastGap` entries: the base text on the base colors and the text colors of the accents at 4.5:1, the accent surfaces against `Base100` at 3:1, and the text on each accent surface at 4.5:1, such as accent surfaces too pale for a very light base override.
- `FloweryComponentSidebar` offers the base color as a color button with a reset (`SidebarBaseColorItem`, `BaseColorText`, `PickBaseColorCommand`, `ResetBaseColorCommand`) and the backdrop as a selector of the theme backdrop, the effects, a color or an image file, where the color or image in use shows as an entry of its own (`SidebarBackdropItem`, `Backdrop`, `AvailableBackdrops`), below the glass mode switch, which a divider sets apart from the settings above.

#### Controls

- `DaisyButtonGroup` works as a segmented control.
  - `SelectionChanged` reports the added and the removed indices whenever the selection changes, by a click, the keyboard or code; `ItemSelected` stays for every click, also on the selected segment.
  - `SelectedIndex` binds two-way by default, and a click keeps a binding on it. `SelectedIndices` is settable and binds two-way, so a view model can bind its own collection; switching to single selection leaves it as it is, so the multiple selection comes back with the mode.
  - When the template has a `PART_Indicator`, the group slides it under the selected segment in single selection, with a spring, a slight squash and no motion with reduced motion; it works without glass as well.
  - With `AutoSelect` the group is one tab stop. In single selection the arrow keys, Home and End move the selection; in multiple selection they move the focus and Space toggles the focused segment. Screen readers hear the selected segment in single selection and each `DaisyButton` segment as on or off in multiple selection.
- `DaisyRange`: the pseudo-class `:dragging` marks the slider while the pointer holds its thumb or track.
- `DaisyMenu`: the item classes `menu-destructive` and `menu-separator` mark a destructive item and a divider that takes neither the pointer nor the focus and that screen readers skip.
- `DaisyThemeManager.UnregisterTheme` removes a theme that `RegisterTheme` added, such as a product palette selected at run time, together with its `AddTheme` entry, and raises `AvailableThemesChanged`. Built-in themes and the current theme stay registered.
- `DaisyThemeManager.AddedThemes` lists the themes added with `AddTheme` as `DaisyAddedTheme` entries: a snapshot that later changes do not alter, so any thread can read it.
- `RemoveAddedTheme` on `DaisyThemeManager`, `DaisyThemeDropdown` and `DaisyProductThemeDropdown` is the counterpart of `AddTheme`. `RemoveThemeOverride`, its former name, is obsolete and calls it.
- `DaisyExpander`, ported from Flowery.WinUI: a section with a clickable header, a chevron and its own header and content padding. The tour editor uses it for its groups of settings.

#### Tour

- `DaisyTour` and `DaisyTourStep`, ported from Flowery.WinUI: a guided tour that explains the existing controls of a window, with a dimmed backdrop, live highlights of the targets, annotations and a step card with Back, Next, Skip and Finish. It does not change app data and does not move the targets. The tour draws in the overlay layer of the window and blocks input to the app while it is open; Tab stays inside the card, Escape skips the tour, and closing it gives the focus back to the element that had it. `Steps` holds the steps, each with a unique `Id` and a target; `PrepareAsync` runs before every visit, also on Back, with the cancellation token of the session, for example to select a tab or create the target, and the tour scrolls the targets into view. `StartAsync`, `NextAsync`, `BackAsync`, `Skip` and `Cancel` drive it, and `Closed` reports one reason per session: `Completed`, `Skipped`, `Cancelled`, `TargetUnavailable` (no window or view with an overlay layer) or `Failed`. The DaisyTour documentation is in `llms-static/DaisyTour.md`.
- `DaisyTour`: a target that cannot be shown never closes a running tour. The step stays open in a warning state: the card waits at its stationary position, its frame and the current progress step take the warning color, a note says what is wrong, and connectors that need the element are hidden. `StepTargetUnavailable` reports the step, the cause (`DaisyTourTargetProblem`: `Preparation`, `Target` or `Annotation`), the annotation, the element and the error once per cause and visit, after the step is laid out.
- `DaisyTourAnnotation`: arrows, lines between two controls, stroke patterns, clouds, speech bubbles and custom geometry or templates, with defaults from `DaisyTour.AnnotationDefaults` and `DaisyTourStep.AnnotationDefaults`. Connectors follow `Straight`, `Curved`, `Elbow`, `SCurve`, `Bezier` or `Custom` paths and reach the real position of a control, also outside the visible area; `RouteLimit`, `RouteLimitCoordinate` and `RouteLimitSide` keep an area between both ends clear.
- `DaisyTour.CardPosition` and `DaisyTourStep.CardPosition` place the step card beside the target or at one of nine fixed window positions, inside the part of the window that the screen's working area shows; the card moves off connector courses where it can. `CardBorderBrush` and the `DaisyTourCardBorderBrush` resource set the border of the card, by default the muted theme text color. The tour follows the global size, the theme, high contrast and right-to-left languages, and the card texts come in the 12 languages of the library.
- `DaisyTourEditor`: edits how an existing tour looks with the same renderer as normal playback. It keeps its draft apart from the active profile, edits values in an inspector and with handles on the preview, moves the step card, and has `ImportJson`/`ExportJson`, `Apply`/`Discard` and `Undo`/`Redo`. `DaisyTourStyleProfile` holds the result as JSON (schema version 1), which `DaisyTourStyleProfileSerializer` reads, writes and checks against the IDs of the tour; `DaisyTour.StyleProfile` applies it.

#### Carousel GL

- `CarouselGlEffectHost` in Flowery.NET.Skia, ported from Flowery.WinUI: a control that draws carousel transitions and effects with SkSL shaders (`SKRuntimeEffect`) through the Skia renderer of Avalonia, so they run on Windows, Linux, macOS, in the browser, on Android and on iOS, without a WebView. `EffectKind` selects one of the 51 effects of `CarouselGlEffectKind`: masks, blinds, slices, checkerboard, spiral, matrix rain, wormhole, dissolve, pixelate, flips and cubes, fades, slides, pushes, zooms, covers, reveals, wipes and Random, the pan, zoom, drift, pulse, breath and throw effects, and a text fill. `OverlayEffect` puts a continuous effect over a transition; `IntervalSeconds`, `TransitionSeconds`, `TransitionSliceCount`, `TransitionStaggerSlices`, `TransitionSliceStaggerMs`, `TransitionPixelateSize`, `TransitionDissolveDensity` and `TransitionFlipAngle` tune it. Out of view, in a hidden parent and with reduced motion the host pauses and keeps its last frame. A change draws its frame at once, also in a minimized window (images from `http(s)` URLs load first), and the host reads each image once while it is loaded. The documentation is in `llms-static/FloweryCarouselGL.md`.
- `CarouselGlEffectRegistry` and `CarouselGlEffectDefinition` hold the mode (`CarouselGlMode`), variant and images of each effect; `Register` gives an effect the images of an app, as `avares://` resources, files, `http(s)` URLs or data URIs.
- `CarouselGlNativeHost`, `CarouselGlEngine` and `CarouselGlCanvas` host custom SkSL programs: a host creates its engine in `CreateEngine()` and its effect in `CreateConfiguration()`. `ReadFrameAsync` reads the Skia backend, the frame count and the center pixel of a frame, also at a given time of the animation, and `IsRendererInitialized`, `LastRenderError`, `RenderFailed` and `CompileShadersAsync` report the state of the renderer. A renderer error stays visible in the host.

#### Kiosk

- Flowery Kiosk (`Flowery.NET.Kiosk` with the host `Flowery.NET.Kiosk.Desktop`), ported from Flowery.WinUI: a demo app for Windows, Linux and macOS that cycles through six slides, each with its own theme: authentication, data visualization, communication, enhanced controls, runtime scaling and background patterns. The slides change every eight seconds with a fade, through `FlowerySlideshowController`, and the arrow keys, Space, N and P move between them by hand; only one transition runs at a time, and a manual move restarts the eight seconds. A bar counts down to the next slide while autoplay runs; it stays empty in manual mode and with reduced motion, where the slides change only by hand. `--manual` turns autoplay off. When the window closes, the slides stop their timers and animations, and the runtime scaling slide gives back the scale settings it changed. A failure ends the app with exit code 1 and writes `crash.log` to the state folder (`FLOWERY_STATE_ROOT`, by default `Flowery.NET.Kiosk` in the local application data).
- Kiosk: `--smoke-test <absolute XML path>` runs 34 checks in the real window and writes them to an XML report with a log and screenshots: every slide with its theme, function and rendered pixels, the scaling geometry at seven zoom levels, the release of timers after unload, manual navigation in both directions and by keyboard, also with keys typed into a field of the login slide, a navigation that cancels a running crossfade, the progress bar and one automatic cycle of eight seconds per slide, after which a manual move gives the next slide the full eight seconds. `scripts/test_kiosk.ps1` builds the app, runs it and checks the report; CI runs it on Windows and on Linux (Xvfb), on macOS on demand, and uploads the report as the artifact `kiosk-smoke-<OS>-<configuration>`. Before the smoke run, CI runs `Flowery.NET.Kiosk.Tests`, which test the command line, the report and the login slide left before its entrance ended. In the smoke run the window does not take the focus, and `FLOWERY_KIOSK_POSITION=x,y` opens it at that point in pixels, such as on a second screen.

#### Scheduler

- `DaisySchedulerToolbar`: the scheduler toolbar as its own control. The first row holds the date range as a title that opens a date picker, previous and next, Today, the host buttons and the settings; the second row holds the views as icon segments with tooltips, the selected one raised. Its heights, icons and title follow the design tokens of the scheduler size; the title writes month and day in the order of the culture and counts years in its calendar, with the year first for a month where the culture writes it first, and for days only where it also writes the month before the day (such as Japanese), and where the first row is too narrow, it wraps: the host buttons and the settings move right-aligned below the date and the navigation, which wrap as well where needed. `DaisyScheduler.ShowToolbar` (default `true`) hides the built-in toolbar, so another one can be placed elsewhere with its `Scheduler` set. `SchedulerToolbarButton.IconData` shows a host button as a line icon, with ready-made icons in `SchedulerToolbarIcons`.
- `DaisyScheduler`: `ShowWeekends` (default `true`) hides Saturday and Sunday in Month, Week and Planner, also from the settings menu. Month and Week show the other five days of each week; the Planner shows Monday to Friday, which for a week that starts on another day than Saturday, Sunday or Monday are the five weekdays that share the most days with that week.
- `DaisyScheduler.VisibleResourceIds` shows only the given resources: their appointments, their columns in Day and Week, and their lanes in Planner and Timeline.
- `DaisyScheduler.ColumnZoom` widens the day columns of Month, Day and Week and the hours of Planner and Timeline from 1 to 4 times the width that fits them into the view, so appointments on a phone show more than their start. Users zoom by dragging the right edge of a column heading with the mouse, as in a table, where every column follows, with Ctrl (Cmd) and the mouse wheel, by spreading or pinching two fingers, by a double tap or double click on a column heading, which switches between the fitted columns and twice their width, and with a Column width choice in the settings menu, translated into the 12 languages. A zoom keeps the day under the fingers or the pointer in place and does not build the view again. `DaisyScheduler.StateKey` keeps the user's zoom in `StateStorageProvider`; the Gallery sets it and names the gestures in its hints.

#### FlowKanban

- `FlowKanban`: on a touch screen, on Android, iOS and in the browser, spreading two fingers zooms the board in and pinching them zooms it out, one size tier per quarter of their distance, within the tiers of the zoom buttons (`ExtraSmall` to `ExtraLarge`), as `DaisyScheduler` does with its columns. It works in the standard, compact and swimlane layouts, also with fingers between the parts of a layout, such as the column choice and the column of the compact layout. Once the second finger lands, the pinch takes both fingers: the board does not scroll, and on Android and iOS a pending hold of the first finger selects no card and a card it drags goes back without a drop. One finger works as before. The Gallery names the gesture in the touch features of its Kanban page.
- `FlowKanban`: a board lower than 480, such as on a phone on its side, gives its height to the cards. The search moves beside the board title, the status bar shows only a status message, and the room around the columns, the column headers and Add Card are flatter (the `:short` pseudo-class of `FlowKanban`, `FlowKanbanColumn` and `FlowKanbanAddCard`). On a phone on its side the cards had about 20 of 411 pixels; they have about 170 now.

#### Gallery

- Gallery: a Glass category in the sidebar with its own page for all glass demos: the new Glass Button and Glass Controls sections, and Glass Card, Liquid Glass, Bitmap Capture, Full Width and the SkiaSharp matrix, which were on the Cards page. The sidebar search finds the glass navbar, input, badge and modal under Glass Controls, and the glass button group, range, toggle and menu under Glass Interface, through the new `SidebarItem.SearchTerms`, further words the search matches without showing them. The Glass Button section shows the three animated backgrounds in pairs, one row per effect with its gradient and shader version side by side, so a narrow window keeps each pair together. The sidebar entry DaisyGlass (Simulated Glass), which led to no section, is gone.
- Gallery: a Glass Button section shows the variants, styles, sizes, blur modes, gradients, patterns and a custom fill over a backdrop with a moving disc, which can be stopped and rests while its section is out of view or its page is hidden.
- Gallery: a Glass Controls section combines a glass navbar over scrolling content, a sign-in card with glass inputs, badges and buttons, and a glass dialog.
- Gallery: a Glass Interface section shows the glass button group, glass buttons, the slider with its lens, a glass search field and the glass menu over a wave backdrop, with a switch between dark and light glass.
- Gallery: the header is a glass card over glows in the primary and secondary color of the theme; its text and accent bar follow the theme too, instead of a fixed dark slate look.
- Gallery: a `DaisyBackdrop` lies behind all pages, so Glassy shows its wave there and the glass mode its glows. The sidebar offers the base color and the backdrop below the glass mode; the Gallery saves both next to the theme and restores them at startup.
- Gallery: a Tour page with demos for steps, arrows, lines, clouds and bubbles, a custom shape, regions, paths and route limits, and a tour designer with JSON import and export and a replay of the applied design.
- Gallery: a Carousel GL page previews the GL carousel effects in manual, slideshow, random and kiosk modes, with the transition, duration, effect, interval and the slice, stagger, pixel, dissolve and flip parameters, which the Gallery saves, and demos of a mask transition, a 3D flip and the text fill. A Carousel GL Transitions page plays the catalog of 100 gl-transitions shaders, ported to SkSL, one by one, as a slideshow or at random.

#### Release and development

- Release: the Gallery and Photos releases add Windows ARM64, Linux ARM64 and macOS x64 archives, such as `Flowery.Gallery-Windows-arm64.zip` and `Flowery.Photos-macOS-x64.tar.gz`, cross-published on the existing Windows, Linux and macOS runners. The Gallery releases also contain the Browser (WebAssembly) Gallery as `Flowery.Gallery-Browser.zip`, a static site to serve with any web server. CI on pull requests builds the Gallery and checks the Photos package for Windows ARM64 and Linux ARM64, and for macOS x64 in a run started by hand with macOS.
- Development: `scripts/run-linux-desktop.ps1` runs the Desktop Gallery on a Linux desktop (XFCE) in Docker, shown in the browser through noVNC at http://localhost:6080. The image from `docker/linux-desktop` has no .NET SDK; the script publishes the Gallery self-contained for the architecture of the Docker host (`linux-x64` or `linux-arm64`) and mounts it read-only. It builds the image again when it is older than 7 days, from the current base image and packages for Debian's security updates, and removes the image from before. Flowery.Uno shares `docker/linux-desktop` and the image tag. `xwd` and `xdotool` in the image take screenshots and drive input for checks from outside.
- Docs: help pages for `DaisyPasswordBox` and `DaisySlideToConfirm`, which showed only their one-line summary. They cover the properties, events, sizes, keyboard and UI Automation behaviour and the Gallery examples, and name the properties the current templates ignore: `BorderRingBrush` and `ScaledTextFontSize` of the password box, `TrackWidth`, `IconForeground`, `HandleBackground` and `ScaledFontSize` of the slide to confirm.

### Changed

#### Performance

- `DaisyDateTimeline` builds only the days in view. Its default range holds about 120 days, and every one of them was built with its template; the Gallery's date page opens in 0.25 s instead of 1.8 s.
- Accessibility: `DaisyAccessibility.MotionEnabled` and `HighContrastEnabled` are bound once on each window and popup root and reach the controls by inheritance, instead of through two bindings on every control. A value set on a container now also applies to the controls inside it.
- The cells of `DaisyContributionGraph` and the two borders of `DaisyGlassDesigner.ShowOverlayAsync` take their look from control themes (`DaisyContributionCellTheme`, `DaisyGlassDesignerOverlayTheme`, `DaisyGlassDesignerOverlayCardTheme`). As app styles for their classes, the looks were matched against every `Border` of an app. App styles for `daisy-contribution-cell`, `gbd-overlay` and `gbd-overlay-card` still override them. In high contrast the overlay card has no shadow, like other borders.
- The styles for the parts of the `DaisyLoading` variants and of the glyph variants of `DaisyStatusIndicator` are in the templates of their variants. As app styles, they were matched against every `Border`, `Ellipse` and `Path` of an app: a plain `Border` now allocates about 9 KB instead of 31 KB when it appears. With the other changes of this section, opening every Gallery page allocates less than half the memory and takes about a third less time. `Win95Startup` and `Win95StartupColor` share one template.

#### Glass

- Glass: the liquid-glass rim of the `SkiaSharp` mode is drawn on the glass edge and fades inward. Its inner edge was a crisp line with a smaller corner radius, which read as a second, squarer rectangle inside small controls such as buttons and fields.

#### Controls

- `DaisyPatternedCard`: the cards tile the 13 SVG pattern assets of the library by default (`PatternMode` defaults to `SvgAsset` instead of `Tiled`). Svg.Skia draws each SVG once per display scaling into a mask, which the `Foreground` of the card fills, as it colors the generated tiles, so a custom or theme color, also a gradient, applies in both modes. The mask is drawn again when the window moves to a display with another scaling, so the patterns stay sharp. `PatternMode="Tiled"` keeps the generated tiles of 3.x. The asset mode looked for PNG files that the library never shipped and always fell back to the generated tiles; of the SVG files, which lay unused in the repository in a white and a black copy, the white ones are now the masks. Flowery.NET now references Svg.Skia 5.1 (5.2 needs SkiaSharp 4, Avalonia 12.1 uses SkiaSharp 3.119). A build with `-p:FlowerySvgPatterns=false` leaves out the package and the assets; both modes then draw the generated tiles.

#### Scheduler

- `DaisyScheduler`: Planner and Timeline hours are as wide as their header label and a one-hour bar with its whole start time, for the current size, font, culture and clock format, and widen to fill the visible width. A new width rescales the bars in place, and the Planner labels every hour.

#### Gallery

- Gallery (desktop): a publish for a runtime, as in the releases, ships ReadyToRun code, so the Gallery compiles little at startup: it shows its first page in about 1.0 s instead of 1.8 s. The single-file executable for win-x64 grows from 109 MB to 133 MB.
- Gallery: on phones and tablets the hamburger button always shows, so the sidebar can be hidden beside a wide page too; turning the device keeps that choice until the sidebar changes between beside and over the page. A phone or tablet lower than 480 (the compact height of Material Design, a phone on its side) opens the sidebar over the page, so the page keeps its width. On its side the header and the category title bar stay thin, also on pages that fold their intro, instead of only after scrolling, and the Kanban page keeps narrow margins. The desktop keeps its sidebar.
- Gallery: new logo, a six-petal violet flower with one warm petal, shared by the Flowery family (Flowery.Uno uses blue, Flowery.WinUI teal). It replaces the Avalonia default icon and splash everywhere: the Desktop window and executable icon (`app_icon.ico`), the Android launcher icon (adaptive) and splash, the iOS app icon (`AppIcon` asset catalog) and launch screen, and the Browser favicon and splash. The Home banner (`flowery-banner.png`) is redrawn too. `app_icon.icns` is in the Desktop project for apps that build their own macOS bundle; the Gallery's macOS archives are not app bundles and do not use it.
- Gallery: in the glass demos (Glass Card, Liquid Glass, Bitmap Capture and Full Width), every glass panel has a row of six stars. Two stay left of it and four run half behind its lower edge, so sharp and covered stars sit side by side; the panels are 100 apart to make room. The star and diamond rows in the demos' text columns are gone.
- Gallery: the desktop app turns on region clipping (`CompositionOptions.UseRegionDirtyRectClipping`), so the animated glass buttons no longer keep the glass buttons around them redrawing. The Glass Button section uses about 18 % of one CPU core instead of about 78 % before the frame rate, the leak fix and region clipping (Debug build, moving disc stopped).
- Gallery and README: the Gallery home page counts 100+ components instead of 60+ and the README 100+ controls instead of 80+, one for each `Daisy*` control documented in `llms-static`.
- Gallery: the scheduler samples fill the current month, weekends included, and today always has at least four appointments, so Day and Timeline show several appointments on any date.
- Gallery: the scheduler demo selects whose appointments it shows, instead of repeating the resource kind, date format and clock format of the settings menu. Xaver (sales) and Sammy (communications) join with their own appointments, every sample has a realistic description with made-up customers and suppliers (in English, like the subjects), start times spread over the working day, and two Sundays of the month stay free. The appointment editor keeps its fields clear of the scrollbar and has no gap above its buttons.
- Gallery: the scheduler page opens the appointment editor over the right side of the scheduler, which keeps its width, instead of beside it. A press on the scheduler or Escape closes the editor while nothing in it was changed; with changes it stays open until Save or Cancel. A page narrower than 600 keeps 8 instead of 24 at its sides. On Android the page hides the Gallery header, and its compact title bar folds the description and the options away; they start folded, a tap on the bar shows them, and on a phone the menu button moves into the bar. The hint below the scheduler names the touch gestures there instead of clicks and keys.
- Gallery: the scheduler's appointment editor picks the start and end dates with `DaisyCalendarDatePicker` instead of text fields, in the scheduler's date format and with its first day of the week; a start moved onto or past the end moves the end along, keeping the duration, and an end moved before the start moves the start. It puts the date and the time of the start, and of the end, on one row, and on Android it folds the description and the options of the page when it opens.

#### Release and development

- Release: the library, Gallery and Photos release workflows attest the build provenance of every asset they upload, verifiable with `gh attestation verify <file> --repo tobitege/Flowery.NET`, and publish `SHA256SUMS.txt` with the SHA-256 checksum of each asset. The release notes explain both checks.
- Release and CI: before the release workflow publishes Flowery.NET, Flowery.NET.Skia and Flowery.NET.Kanban, `Flowery.NET.PackageTest`, an app that references only these packages, checks that a glass with `BlurMode="SkiaSharp"` gets the live blur and that a `FlowKanban` with the styles from the README shows its board. CI runs the check with the packages of every commit. `scripts/test_packages.ps1` runs the app locally, also with the packages on nuget.org after a release.
- Release and CI: publishing the desktop Gallery and Flowery Photos for a runtime no longer downloads runtime packs neither app uses. The SDK fetched the ASP.NET Core runtime pack, and for Windows also the Windows Desktop pack, about 13 MB per runtime, or 50 MB on Windows (`DisableTransitiveFrameworkReferenceDownloads`).
- Development: the headless tests run on xUnit 4 through the ProTest packages (`ProTest.Avalonia.Headless.XUnit.v4`), which replace `Avalonia.Headless` and `Avalonia.Headless.XUnit`, and share one application across the test assembly; every test, plain facts included, runs on its UI thread. A test that leaves global state changed, such as an applied theme or the culture, fails and the state is put back; a test checks that no static field set when its type initializes holds an Avalonia object. Clicks and keys in the tests go through the window, so hit testing and the focus decide what receives them, as for a user. Copied tests of the number input, accessibility, mask input and localization are merged into table-driven tests that check exact output. The localization tests check every key-shaped text in the code against English, every language against English, and loading every language at run time, from the shipped resources instead of fixed lists. Tests that register themes remove them again.
- README: the introduction says what Flowery.NET is, on which platforms it runs and where it follows DaisyUI, and the feature list covers themes, design tokens, sizing, controls, scheduler, Kanban, touch, glass, the neumorphic effect, accessibility, localization, the demo apps, the tests and the target frameworks, like the README of Flowery.WinUI. The theme dropdown counts 37 built-in themes.
- CI: pull requests and pushes that change only documentation (the Markdown files, `llms-static` and the docs tooling in `Utils`) skip the build (`ci.yml`) and the dependency audit. The new Docs workflow (`docs.yml`) checks pull requests and pushes to `main` and `alpha` on one Ubuntu runner with a read-only token and no secrets: `Utils/check_characters.py` fails on characters that do not print, such as bidirectional controls, zero-width characters and Unicode tags, except inside emoji; the docs and the site build as for the deployment; and the documentation tests run. A push to `avalonia12` gets the same checks in the docs deployment (`generate-docs.yml`), which deploys nothing when one fails.
- CI: a job builds Flowery.NET with `-p:FlowerySvgPatterns=false`, without Svg.Skia and the SVG pattern assets, and runs the headless tests against that build.
- CI: pull requests start the apps they build. The Browser Gallery is published as for a release and opened in headless Chromium; the check fails when the home page, the sidebar, a theme or a size change, or the browser console shows a problem. The Android Gallery is built for `android-x64` instead of `android-arm64` and started on an emulator (API 35); it must install, open a page and apply a theme without a crash, and its logcat is uploaded. The published Flowery Photos opens, edits, saves and reopens a photo on Windows, Linux and macOS and keeps its window size across a restart. The runtime UI tests run on Linux (Xvfb) and macOS as well, except the glass tests that compare Windows screen captures; Linux skips the test of an embedded TopLevel, which its X11 platform cannot create. `scripts/README.md` describes the checks.
- CI: the iOS simulator workflow builds the Gallery for iOS 26.5 with Xcode 26.6 (`-p:FloweryIosSdkVersion=26.5`). The project targets iOS 26.0 by default, whose .NET pack accepts only Xcode 26.0, so the build failed with Xcode 26.6. The app is signed ad hoc: built with `EnableCodeSigning=false`, its libraries were unsigned, and the simulator killed it at launch (`Code Signature Invalid`). A failed capture now keeps the crash reports of the app.
- The library, FlowKanban, the Gallery (desktop, Android, iOS) and Flowery Photos are version 4.0.0.

### Removed

#### FlowKanban

- Flowery.NET.Kanban: the unused internal user-provider stack: the user management view, the local and composite user providers, the provider tokens and the identity links, with their texts in all 12 languages. Boards name assignees through `AssigneeAdapter`, as before. Every removed type was internal; the only public part that goes is the resource key `KanbanUserAvatarContentTemplate`, the avatar template of the user management view. Settings the stack saved are left in place and no longer read.

### Fixed

#### Glass

- Glass: in `SkiaSharp` mode, a `GlassSaturation` other than 1 no longer tints a gray backdrop. The saturation matrix was transposed, so neutral colors turned magenta at 1.2, as in the glass range theme, and green at 0.5.
- `DaisyGlass`: the white top shine of the glass, 60 DIP high, no longer makes a glass without a height of its own at least 60 DIP tall; the glass takes the height of its content again. A lower glass, such as the track of a glass button group, had more room above and below its content than at its ends.
- Glass: in `SkiaSharp` mode, overlapping glasses no longer keep each other redrawing in full after a change behind them. Each glass ended its full redraws on its own, so one that started a frame later also stopped a frame later, and its last redraw looked like a change behind the other, which started again; with slow frames, as on CI, this went on without end. The glasses of a window now redraw in full in the same frames and stop in the same frame. A glass whose backdrop color was due for measurement no longer redraws on its own from a timer after that: such a redraw also looked like a change to the glasses it overlaps and started them again, depending on timing. The measurement now keeps the shared redraws going until it ran, and the redraws count frames instead of milliseconds.
- Glass: in `SkiaSharp` mode, the glasses no longer start redrawing in full again after they stopped. The last measurement of the backdrop could change the text over a glass right after its full redraws ended; that text, redrawn alone, repainted part of the glass, which looked like a change behind it. The full redraws now run until a new backdrop color is drawn. A repaint of all of a glass that is no redraw of its own is measured too, at most once a second and in one frame at most, so the text contrast follows changes that Avalonia repaints in full, such as a sibling moved by a layout pass, which marks the whole panel dirty. Glasses that overlap a glass joining its full redraws join with it, so a glass inside another no longer starts the outer one again.
- Glass: in `SkiaSharp` mode, content moving behind a glass no longer leaves streaks or a tinted rectangle. A frame redraws only the changed area, but the blur spreads the change further, so the edges of that area kept the old blur. While the backdrop changes, the glass now redraws in full on every frame and returns to partial redraws about 0.3 s later. A glass that a scroll viewer or another ancestor clips counts only its visible part, so nested glass controls at the edge of a view no longer keep each other redrawing. With region clipping, the redrawn area can be several separate rectangles whose bounds span the glass, so the glass then checks it cell by cell, with at most 32 cells along each side. The backdrop snapshot covers only the glass and its blur margin instead of the whole window.
- Glass: in `SkiaSharp` mode, a glass disposes the rounded rectangles and gradient shaders it draws with, and the shader backgrounds dispose their uniforms. They were left to the finalizer, which then ran almost all the time while glass was on screen.
- Glass: in `SkiaSharp` mode, a glass follows its `Opacity` and that of its parents, as in a fade. Its blurred backdrop, tint, highlights, rim and dispersion stayed opaque, because Avalonia applies opacity to each paint and the live glass applied it to none.
- Glass: a `DaisyGlass` without a fixed size in `BitmapCapture` mode keeps its size. The captured backdrop reaches up to 20 past each edge and was part of the measure, so every capture widened the glass until it filled its background container.

#### Themes

- `DaisyThemeManager`: themes change again in apps whose publish trims every assembly, such as the Browser Gallery. A theme palette loads by URI through the compiled XAML loader of Flowery.NET, which nothing referenced directly, so the trimmer removed it with every palette but Light and Dark. Choosing a theme then changed only the text of the theme dropdown, whose previews stayed grey and which showed Light while Dark was applied.
- Themes: muted text (`DaisyBaseContentMutedBrush`), such as input labels, helper texts and stat titles, reaches 4.5:1 on `Base100` and `Base200` in every theme. The base text at 70 percent stayed below that in Caramellatte, Coffee, Emerald, Nord, Retro, Silk, Valentine and Winter; there the brush gets only as much more opacity as it needs, from 0.71 to 0.90, also under a `BaseOverride`. The other themes keep 70 percent, and a palette that sets the brush itself keeps its own.

#### Controls

- `DaisyInput` and `DaisyCard`: a control that does not scale (`FloweryScaleManager.EnableScaling` false) keeps the fonts of its size inside a scaled area. A size change applied the scale factor of the scaled ancestor anyway, so an input in the Kiosk's scaling demo, which sets the sizes itself, showed its text at up to twice the size; `DaisyBadge`, `DaisyClock`, `DaisyPasswordBox` and `DaisyStatusIndicator` already checked this.
- `DaisyToggle`: dragging the knob sideways threw a `NullReferenceException`, because the template had no `PART_SwitchKnob`, which `ToggleSwitch` measures a drag against. A drag over half the track now switches the toggle.
- `FloweryComponentSidebar`: item icons are looked up in the application resources each time. A static cache kept the first geometry found for a key and gave it to every item created later, also after the resources changed or in another application on another thread.
- Accessibility: the names of the number input (`DaisyNumericUpDown`) and its increase, decrease and clear buttons, of the increase and decrease buttons of `DaisyNumberFlow` and `DaisyRange`, and of the previous and next buttons of `DaisyCarousel`, `DaisyStack` and `DaisyTabsHeaderButtons` are translated into the 11 other languages; screen readers announced them in English. `DaisyNumberFlow` keeps its English name as the control name.
- Accessibility: `DaisyRating` announces its stars, such as "Rating: 3 of 5 stars", in the language of the controls; the "of ... stars" part was always English.

#### Scheduler

- `DaisyScheduler`: single-line appointment chips (Month and Agenda) show the start as `AppointmentContext.CompactStart`, so a 12-hour clock reads "7a" or "12:30p" instead of "7:00 AM"; a 24-hour clock still reads "07:00". The default chip did not use the property that exists for this purpose.
- `DaisyScheduler`: selecting an appointment no longer shifts the layout, and the selection stands out. The selection changed the frame border from 1 to 2 pixels in the primary color, which resized Month chips, moved the content of every appointment and looked like the primary color bar of most appointments. The frame border now keeps its thickness and takes the theme text color, and the background is tinted toward that color.
- `DaisyScheduler`: the color bar of an appointment follows the rounded corners of its frame. It was a square strip inside the frame and covered the rounded border on the left.
- `DaisyScheduler`: single-line chips and bars (Month, Agenda, Planner, Timeline) always show the whole start time. Time and subject were one trimmed text, so a short bar showed only "11…". The start time is now never trimmed: a Planner or Timeline bar is at least as wide as its start time, however short the appointment, and as every appointment has a row of its own, a widened bar does not overlap another; status icons and side tiles show only when they fit beside it, and the subject takes the rest or is hidden when not even two characters and an ellipsis fit.
- `DaisyScheduler`: on touch or pen, as in the apps of the platforms, a tap on an appointment asks to edit it, and holding it selects it; the finger then moves it, or resizes it from an edge up to 12 DIP wide, at most a quarter of the appointment each. While appointments are selected, a tap adds one to the selection or takes it out. Any swipe without a hold scrolls the view, also over a free slot, where a tap selects the slot and a double tap asks to create an appointment; a tap that stops a scrolling view opens nothing. Avalonia's scroll gesture took over every touch drag, so an appointment could not be moved by touch, and a swipe stopped after a few pixels or created an appointment where the view could not scroll.
- `DaisyScheduler`: on touch or pen, two quick swipes over a free day of Month, or over the all-day row of Day and Week, opened the editor for a new all-day appointment. A press there is now decided on release, like one on a free time slot, so a swipe only scrolls. A double tap, on a free time slot, day or appointment, needs two taps in a row: Avalonia counts every press at the same spot, a swipe too, so after swipes a double tap on an appointment did not edit it, and a third tap edited it again.
- `DaisyScheduler`: at some window widths, the Planner and Timeline hours came out one pixel wider than the visible width, so the view scrolled sideways by one pixel. Dividing the visible width by the minutes and multiplying back can land a hair above it, and layout rounds that up to a whole pixel.

#### FlowKanban

- `FlowKanban`: on Android and iOS, as in `DaisyScheduler` and the apps of the platforms, a tap opens a card's editor and holding a card selects it; while cards are selected, a tap adds a card to the selection or takes it out. Taps are decided on release and count only if the finger did not move. Before, a double tap toggled the selection and was decided on the second press, which a swipe makes as well, so two quick swipes over a card selected it, and a selected card could be unselected only with Clear selection. A tap or click on a free place of the board clears the selection. A card looks up its board when it is tapped, so this also holds for a card realized just now, such as while a long column scrolls, which a touch can reach before its `Loaded` handler ran.
- `FlowKanban`: on Android, cards could not be dragged within or between columns. Avalonia has no platform drag and drop there, so the drag started by a card did nothing. After a hold, the finger now drags a card inside the board: a copy follows the finger, the column under it shows the drop position, the release moves the card as a drop does, and the board scrolls along at its edges. The mouse drag is unchanged.
- Kanban dialogs (`FlowKanbanDialogBase`): on Android the on-screen keyboard covered their lower part, such as Save and Cancel of the task editor. A dialog now moves into the part above the keyboard, at most as high as that part and below the status bar, and brings the focused field into view.
- `FlowKanban` auto-save: an edit that waited for its auto-save (up to the debounce delay) could be lost or saved to the wrong place. The waiting save now runs at once in each of these cases:
  - The board leaves the visual tree, such as when its window closes. Before, the timer kept running: the save came later, wrote the last board ID into whatever state storage was current then and set it again after the home view had cleared it, or never happened when the app ended first. It now runs before the home view clears the last board ID.
  - The app goes to the background. On Android and iOS leaving the app keeps the board loaded, so an edit made just before was lost when the system ended the app.
  - `Board` or `BoardStore` changes. Before, the timer saved the board open then into the store set then, so the edit of the replaced board, or the save into the old store, was lost. It now saves the edited board into the store it was made for; a replaced board does not become the last board.
  - A board loads. Before, reopening the open board loaded it without the edit.
  - When the open board is deleted, its waiting edit is dropped instead of saving the board again.
- `FlowKanban` home view: a tap on a board tile did not open the board, and the menu of a tile showed its entries without text and without a command. The view looked up each tile before its item template had built it; it now wires up every tile when it is built, also when the view is attached again and builds its tiles anew.
- `FlowKanban`: on a board lower than its sidebar, the sidebar buttons overlapped each other. The sidebar scrolls instead and keeps the statistics at its bottom while it has the room.
- `FlowKanban`: cards and columns could no longer be drawn when a background thread was the first to use the card or column class. Their shared transparent and drag highlight brushes then belonged to that thread, and drawing them on the UI thread failed. They are immutable brushes now, which belong to no thread.
- `FlowKanban`: the column choice of the compact layout went empty, and the board showed its first column, after the board was wide for a moment, such as while a phone turns. The choice lost its items while another layout showed; it keeps them now.

#### Gallery

- Gallery, Photos app: bold and italic text could end the app with an access violation. The Noto fonts have only regular faces and Inter has no italic ones, and Avalonia reads the bytes for a bold or oblique stand-in through a Skia stream that it neither disposes nor keeps alive, so optimized code (ReadyToRun, NativeAOT, or the JIT once the method is hot) could finalize the stream during the read. Both apps add their fonts with the collections of Flowery.NET.Skia (`WithSafeInterFont()`, `SafeEmbeddedFontCollection`).
- Gallery (desktop): the window keeps its saved size. It opens on the primary monitor and moves to its saved position; on a monitor with another scale that move rounded the size down by 2, so the window shrank with every start. The saved size is applied again once the window is open.
- Gallery: on Android the on-screen keyboard covered the bottom of the page without making it smaller, so fields and buttons under it, such as Save in the scheduler's appointment editor, could not be scrolled into view. The page now keeps clear of the keyboard while it is open, and the focused field is brought into view.
- Gallery (Android): with the keyboard open, the Kanban page left its board no height on a tablet. The page now folds its description and features into the title bar and hides the Gallery header, as the scheduler page does, keeps 8 at the sides below a width of 600, and names the touch gestures in its features.
- Gallery: on a phone, the home page and the header fit the width of the screen. On an iPhone 17 (402 wide) the header title, the tagline, the "View on GitHub" button and the second card of the Special Thanks section were cut off at the right. The header title and the texts of the home page wrap, the hero buttons wrap to a second line, and below a width of 600 the sections keep 16 at their sides and the cards take the width of the page.
- Gallery: the sidebar entries Clock, Password Box and Slide to Confirm were English in every other language; they are translated now. The scheduler editor now shows invalid input in red, and iOS hides the cursor-follow demo of the effects page, which a touch screen cannot drive, as Android does.
- Photos app: the gallery no longer jumps when a photo leaves an album, is deleted or is found missing by a rescan, or when the window or the tiles change size. The photo at the top of the view stays where it was, or the photo after it if it was the one that went. Another album, folder or page, a search and a filter open at the top. After deleting a photo in the viewer, the gallery shows the photo that followed it, or for the last photo the one before it. A click or drag on the timeline puts the chosen date at the top of the view; with photos of different shapes it landed some rows off.

#### Release and development

- Release: the release publishes `Flowery.NET.Kanban` on nuget.org next to Flowery.NET and Flowery.NET.Skia. The README has told users to install the package since it was added in 3.0.0, but no release packed it, so nuget.org had no package with this ID and `dotnet add package Flowery.NET.Kanban` failed. The release notes list the package, `Flowery.NET-lib.zip` holds its DLL and PDB, and `scripts/build_nuget.ps1` packs it too.
- Docs: the documentation site deploys again on every push to `avalonia12`, the default branch. It deployed only from `main`, which has not changed since March, so the site lacked the controls and changes since then, such as `DaisyScheduler`.
- Release: a Gallery release builds every asset and sets its tag on the same commit. `release-gallery.yml` checked out the release branch again in every job, so a push during the run could mix assets of two commits and tag a commit none of them came from. It now resolves the branch once and names the commit in the release notes and the summary.
- Docs site: HTML in the docs is escaped outside code, except `<img>`, `<br>`, `<details>`, `<summary>`, `<kbd>`, `<sub>` and `<sup>` with checked attributes, which are kept balanced so an open tag cannot take in the rest of the page, and links and images keep only relative, `https:` and `http:` URLs (links also `mailto:`). Raw HTML and `javascript:` links went into the pages as they were. Inline code is escaped too: type names such as `StyledProperty<DaisySize>` showed only up to the `<`, and a `*` in code started italics. An escaped `\|` in a table cell is a pipe in the cell, also in code, as on GitHub; it split the cell. Lines that start with inline code get the paragraph spacing of the others, and the `DaisyAccessibility` page shows `Func<bool, bool>` in full.

## [3.10.0] - 2026-10-22

### Added

- `FloweryColorHelpers.GetColorDifference`: the CIE76 color difference (Delta E) between two colors.

### Changed

- DaisyToggle: the knob stays visible in themes whose variant color is close to the track color (e.g. Secondary in the HappyHues themes). A `PART_KnobOutline` ellipse gives it a thin BaseContent outline (50 % opacity), the checked track border takes the variant color, and a checked knob whose color is too close to the track (CIE76 color difference below 20) is darkened on a light track or lightened on a dark one, keeping its hue.
- The library, FlowKanban, the Gallery (desktop, Android, iOS) and Flowery Photos are version 3.10.0.

### Fixed

- `DaisyThemeManager.ThemeChanged` notifies its handlers one at a time. A handler that threw stopped the notification, so every control subscribed after it kept its old theme colors; the failure is now written to the debug output.
- DaisyToggle: a checked `Info` toggle uses the Info color; it fell back to BaseContent.

## [3.9.0] - 2026-10-22

### Breaking Changes

- The template roots of DaisyTable, DaisyList, DaisyStats, DaisyProgress and DaisyKbd are now a `Panel` holding two or three borders instead of a single `Border`. Custom styles that select `/template/ Border` without a name now match the extra layers; select the named parts (`PART_Surface`, `PART_Track`) instead (#59).
- Each DaisyModifierKeys key border now sits in a `Panel` with a shadow layer and an inset overlay; the `Show*` properties hide that panel instead of the key border (#59).
- DaisyWeatherForecast tiles are `DaisyWeatherForecastItem` controls instead of plain borders in the item template (#59).
- DaisyStats always clips its content to its rounded surface. Setting `ClipToBounds="False"` on DaisyStats no longer removes that clip (#59).

### Added

- Added neumorphic (soft UI) effects with `DaisyNeumorphic`: Raised, Inset and Flat modes drawn with `Border.BoxShadow`, a global mode and intensity, per-control attached properties, subtree scopes (`ScopeEnabled`, `ScopeMode`, `ScopeIntensity`), and theme-derived shadow colors (#59).
- About 50 controls with a visible surface take part through a central surface registry. Composite controls draw one surface: `DaisyTable` rows and cells, `DaisyList` rows, and the children of `DaisyButtonGroup`, `DaisyJoin` and `DaisyPagination` stay flat (#59).
- `FloweryComponentSidebar` offers a neumorphic mode selector (`SidebarNeumorphicSelectorItem`), and the Gallery sidebar shows it (#59).
- Kbd, ModifierKeys, boxed Timeline items and WeatherForecast day tiles draw the effect. Toggle tracks, CheckBox boxes and Radio circles are always inset; the toggle knob is always raised (#59).
- Added `DaisyWeatherForecastItem`, the control for one forecast day tile (#59).
- Custom controls take part with `DaisyNeumorphic.RegisterSurface`, `RegisterRefreshTriggers`, `RegisterExclusion`, `RegisterSegmentContainer`, `RegisterShadowPassThrough`, `RegisterEffectSuppression` and `RegisterDisabledByDefault` (#59).
- The Gallery's Effects page has a Neumorphic Effect showcase with its own mode and intensity selector (#59).
- Added a runtime UI test suite that runs in a real desktop window on Windows (#74).
  - `Flowery.NET.RuntimeTests` starts the Gallery application with a test window and runs xunit `[Fact]` and `[Theory]` tests on the UI thread. Before each test it pins the culture, size, motion, contrast, base theme, neumorphic settings and in-memory state storage.
  - `Flowery.NET.RuntimeTests.Runner` and `scripts/test_runtime.ps1` run the suite with a test filter and a window placement on a chosen monitor (`Full`, `UpperHalf`, `LowerHalf`). They write an XML report, a progress log and test images to `TestResults/` and the console log to `logs/`. Tests that call `Assert.Skip` are reported as inconclusive warnings.
  - Every public control of Flowery.NET and Flowery.NET.Kanban is constructed, attached and rendered. Every Gallery sidebar item opens its page.
  - Pixel checks: a shadow that a control shows must change rendered pixels, by default and in the known shadow configurations. Every theme renders the primary, secondary and accent button colors of its palette.
  - Neumorphic pixel checks: every registered surface draws its shadow in Raised, Inset and Flat mode, in the places the mode puts it: light top-left and dark bottom-right for Raised, inside the surface for Inset, and not clipped at the control. Table, ButtonGroup, Join and Pagination stay flat inside, configurations without a surface draw nothing, and turning on high contrast removes every shadow.
  - CI runs the suite on Windows in Debug and Release.

### Changed

- Table, List, Stats, Progress, Avatar, ButtonGroup, FileInput and PatternedCard templates have an unclipped shadow layer behind their clipped surface. DaisyTable also has an overlay above its rows for Inset shadows (#59).
- Table, List, Stats and Skeleton no longer set `ClipToBounds="True"` in their themes. They still clip through the Avalonia 12 default for templated controls; Skeleton additionally clips its text content (#59).
- The Modal dialog box and the TagPicker selection container have template names (`PART_Dialog`, `PART_SelectedContainer`) (#59).
- DaisyToggle has a `PART_KnobShadow` border that follows the knob. While its tiles draw the effect, DaisyWeatherForecast lifts its default clip so their shadows can extend past the strip (#59).
- The surface borders of Alert, AccordionItem, Badge, Collapse, Countdown, Dock, Mockup, WeatherCard, WeatherMetrics and WeatherForecastItem are named `PART_Surface` (#59).
- The library, FlowKanban, the Gallery (desktop, Android, iOS) and Flowery Photos are version 3.9.0.
- The 19 native review probes (glass backdrop, popup placement, range automation, Skia cache, scaling lifetime) moved into the runtime suite. `Flowery.NET.Tests.Native` and `scripts/test_review_native.ps1` were removed.

### Removed

- Removed the legacy RESX scripts `Utils/check_resx_keys.py`, `Utils/sync_resx_keys.py` and `Utils/convert_resx_to_json.py`. The library has used JSON localization without any `.resx` files since 1.5, and CodeQL flagged the scripts' XML parsing.

### Fixed

- The Gallery's `MainView` subscribes to the culture and size change events only while it is attached, so a detached view and its cached pages can be collected.
- `DaisyNumberFlow` draws the neumorphic effect only with `ShowControls`. Without it the number has no visible surface, but a shadow box was drawn around it.

## Desktop app releases - 2026-10-21

### Added

- Added the manual Release Photos workflow with independent `photos.N` release tags and no NuGet publication or library version change.
- Photos releases include Windows x64, Linux x64, and macOS ARM64 packages with external fonts, their license, and all ten sample photos.

### Changed

- Gallery releases now include Linux x64 and macOS ARM64 archives alongside Windows x64 and the existing Android APKs.
- CI verifies Photos publish contents on all three desktop platforms and builds Gallery packages for the same platforms.

## Flowery Photos - 2026-10-21

### Added

- Added Flowery Photos, an Avalonia 12 desktop photo viewer and editor for Windows, macOS, and Linux (#52, #71).
- The photo library supports folders, favorites, albums, imports, search, filters, grouping, and file watching.
- The viewer supports zoom, slideshows, crop, rotation, adjustments, fourteen filters, markup, undo/redo, and JPEG/PNG export.
- The app includes ten sample photos, twelve languages, themes, size settings, and UI Automation support.
- Fonts and sample photos ship as separate files under `Assets/Fonts` and `Assets/Samples`, with font copyright notices and the OFL-1.1 license.

## [3.8.0] - 2026-10-19

### Changed

- Updated all Avalonia packages to 12.1.4 across the library, Gallery platforms, and test projects (#68).
- Updated `Microsoft.Extensions.DependencyInjection.Abstractions` to 10.0.13 (#66).
- Updated AndroidX SplashScreen to 1.2.0.3 and AppCompat to 1.7.1.4 (#67, #69).
- Updated `Microsoft.NET.Test.Sdk` to 18.11.0, `xunit.runner.visualstudio` to 4.0.1, and `coverlet.collector` to 10.1.0 (#62, #64, #65).
- CI runs the full library test suite in Debug and Release, then generates documentation before its route checks (#60).

### Security

- Dependabot checks NuGet and GitHub Actions weekly, covers the native test project, and groups Avalonia updates (#60).
- CI audits direct and transitive NuGet dependencies in all C# projects. The default branch submits the resolved dependency graph to GitHub (#60).
- Updated the NuGet Trusted Publishing login action to 1.2.0 (#60).

### Fixed

- Scheduler format tests use runtime culture data on Windows and Linux (#60).
- Lifecycle GC tests process pending headless rendering teardown before checking weak references (#68).

## [3.7.0] - 2026-10-17

### Added

- Four controls ported from Flowery.WinUI, with the same properties and events (#57):
  - `DaisyCalendarDatePicker`: a `CalendarDatePicker` styled like `DaisyInput` (variants, sizes, `BorderRingBrush`), with the Daisy calendar icon and a `Date`/`DateChanged` API alongside `SelectedDate`. The popup calendar uses Daisy colors, follows `Size` and highlights today.
  - `DaisyBreadcrumbBar`: a breadcrumb trail from `ItemsSource` with chevrons, the last item as the current location, and an `ItemClicked` event. Leading items collapse into an ellipsis menu when the bar is too narrow.
  - `DaisyResizableColumnsHost`: an `ItemsControl` whose columns share one `ColumnWidth`. A grip appears between columns on hover and resizes all of them; the keyboard works too. `MinColumnWidth`/`MaxColumnWidth` limit the width.
  - `DaisyTooltip`: wraps content and shows `Tip` in a Daisy tooltip with `Variant`, `Placement` and `IsOpen`.
- Gallery: sections and sidebar entries for the four controls (Data Input, Navigation, Layout, Feedback), searchable by class name, with sidebar names in all 12 languages.
- Localization: `BreadcrumbBar_More` (the ellipsis button's name) in all 12 languages.

## [3.6.2] - 2026-10-16

### Changed

- `SidebarItem` has an optional `ControlName`, and the `FloweryComponentSidebar` search matches it in addition to the translated name, ignoring case, spaces and punctuation (#55). In the German Gallery, "Tag-Auswahl", "DaisyTagPicker", "TagPicker" and "tag picker" all find the tag picker.
- Gallery demo section headers show the translated sidebar name followed by the control class, e.g. `Tag-Auswahl (DaisyTagPicker)`, and update when the language changes (#55).

### Fixed

- `DaisyColorPickerDialog` and `DaisyScreenColorPicker` are localized (#53). The dialog title, labels, OK/Cancel and the Undo/Redo tooltips and automation names, and the screen picker hint were hard-coded in English; they now use new `ColorPicker_*`, `Common_Ok` and `Common_Cancel` keys in all 12 languages. The screen picker redraws its hint when the language changes.
- `DaisyTagPicker` available tags are readable on dark themes again. They used the Neutral outline button, whose text and border nearly match the dark background; they now use the Default outline (base content text and border).

## [3.6.1] - 2026-10-15

### Fixed

- OTP paste normalizes separators before applying the code length. Delayed paste cannot change slot text or the value after removal, slot replacement, or reattachment.
- Numeric paste filters and replaces the selection once. Pending clipboard reads cannot modify a detached, read-only, or replaced editor. Unlimited decimal digits are preserved; input exceeding a length limit is rejected without truncating the number.
- Refreshing Kanban assignee options preserves the selected filter and its criteria.
- Clearing the weather service or location cancels the current load. Detached cards do not publish old results or request forecast and metrics data afterward.
- Per-character WaveText preserves text changes made during animation when stopped or reattached.
- Glass backdrop capture includes only content behind the glass, respects paint order and ZIndex, and renders directly into the required capture area. Large parent containers no longer require a full-size intermediate bitmap. Skia redraws changed tint, corner radius, and lighting.
- Glass backdrop capture preserves shadows from borders and content presenters whose layout bounds lie outside the capture area.
- Glass backdrop clipping preserves template content at the corners and applies rounded clips only to borders that request them.
- Glass backdrops retain their original position and size on screen. Reduced capture resolution and blur padding no longer shrink or shift the background, including near container edges.
- Scaling releases trackers when an embedded, non-window top-level is disposed.
- Theme dropdown selection and hover labels use a contrasting foreground derived from the active background.
- Scheduler views now resize existing appointment controls and preserve their scroll position without rebuilding the view.
- Day and Week appointments reserve enough width for overlapping time ranges and show optional details only when complete rows fit. Duplicate status indicators are removed.
- Scheduler tooltips use theme surface colors, a visible border, and design-token padding.
- The Calendar month navigator highlights days with appointments, including daily and continuous spans, and respects the resource-kind filter.
- Scheduler settings use compact row spacing, share the tooltip surface colors, and reserve space for the vertical scrollbar.
- The Gallery Scheduler demo fits shorter windows without covering its options or help text.
- Scheduler multi-selection moves use the selected visible resource columns, preserve other resource assignments, and retain column selection after host data refreshes.
- Scheduler move and resize requests reject invalid daily time windows, including midnight crossings. Group edits are rejected together if any selected appointment would become invalid.
- Scheduler clicks, drags, and external drops reject nonexistent local times during daylight-saving changes without throwing or publishing changes.
- Hiding idle Scheduler resources uses the displayed time basis: stored times in Day and Week, and resource-local times in Planner and Timeline.

## [3.6.0] - 2026-10-15

### Added

- Added `DaisyScheduler`, adapted from the MIT-licensed Xtreme.Components scheduler, with Day, Week, Month, Agenda, resource Planner, and horizontal Timeline day views.
- The scheduler uses Flowery themes, design tokens, all five size tiers, and all twelve supported languages. It supports selection, move, resize, creation, deletion, tooltips, decorations, templates, and external drops through host events.
- Added a Scheduler Gallery page with sample appointments, resource grouping, an appointment editor, a context menu, and read-only mode.
- Added resource kinds, occupancy queries, and named, collapsible Timeline groups with host-defined criteria such as departments.
- Added configurable week rules, editor time intervals, regional date/time conventions, and 12/24-hour clocks, with format selectors above the Gallery demo.
- Added continuous and daily appointment spans, separate appointment rows, overlap confirmation, and an optional editor color palette.
- Included the upstream copyright and MIT license in the library output and NuGet package.
- Added Scheduler usage, API, and localization documentation, with Custom Controls entries in the generated help and `llms.txt` indexes.
- Added a Scheduler Calendar view with week numbers, month navigation, resource-kind filtering, and a scrollable daily list with wrapped appointment text.
- Added a resource-kind selector to the Scheduler Gallery demo and translated the new calendar labels in all twelve languages.
- Added shared system-contrast and reduced-motion preferences, application overrides, and custom contrast application support.
- Added automation providers and keyboard actions for rating, progress, color controls, breadcrumbs, slide confirmation, sidebar favorites, and Kanban selection.
- Added a vertical resize grip with keyboard support to DaisyTextArea, and functional pinned table headers, footers, and edge columns.

### Fixed

- Fixed Kanban bulk date editing, saved tag selections, stale board/user loads, filter synchronization, keyboard navigation, and task date flags.
- Fixed NumberFlow digit editing for decimal places, cultures, signs, leading zeros, percentages, scaling, bounds, and wrapping.
- Fixed carousel content ownership and slide transitions, read-only numeric editing, repeated copy feedback, color editor synchronization, and date timeline navigation.
- Fixed contribution graph year coverage, clock notifications, theme initialization, and programmatic theme selection.
- Fixed timer, event, animation, and request lifetimes across detach, reattach, cancellation, and template changes.
- Fixed stale glass captures and connected card glass settings to the shared material implementation.
- Fixed input accessibility metadata, localized password/OTP actions, Kanban dialog focus, editor color choices, and subtask renaming.
- Fixed forecast unit and precipitation labels, shared table column widths, and animated text image fills.
- Corrected API and design-token documentation. Documentation generation now merges partial APIs, includes Kanban/helpers/guides, and resolves local links and fragments consistently.

## [3.5.0] - 2026-10-10

### Breaking Changes

- **Global size reaches every control:** `FlowerySizeManager` now tracks every loaded control that declares a `StyledProperty<DaisySize>` named `SizeProperty` and supplies the current tier to it. Previously only a handful of controls subscribed. Controls that were sized by the one-shot visual-tree walk, or not at all, now follow `ApplySize()` as well. A `Size` set in XAML, code, a style or a binding is never overwritten; use `IgnoreGlobalSize` to opt a subtree out.
- **`FlowerySizeManager.CurrentSize` defaults to `Medium`** (was `Small`) so that applications which never call `ApplySize()` keep the class defaults. `Reset()` resets to `Medium`. Applications that relied on the implicit `Small` default must call `ApplySize(DaisySize.Small)` on startup.
- **Visual-tree propagation no longer creates local values:** the walk uses `SetCurrentValue` and skips controls with a base value. Code that relied on `IsSet(SizeProperty)` being `true` after propagation must use `GetBaseValue` instead. Plain CLR `Size` properties without a `StyledProperty` are no longer propagated.
- **One font-size ladder:** the `DaisySize*FontSize` tokens are now 10/12/14/18/20 (were 8/10/12/14/16) and mirror `FlowerySizeManager.GetFontSizeForTier`. `DaisyKbd*FontSize`, `DaisyMenu*FontSize` and `DaisyBadge*FontSize` use the same values; badge heights grew to 16/20/24/28/32. Every control that uses these tokens renders larger text at the same tier. Override the tokens in `Application.Resources` to restore the previous values.
- **`DaisyControlLifecycle` handles themes only:** the constructor parameters `getSize`, `setSize` and `subscribeSizeChanges` were removed. Update custom controls that used the helper for size changes; global size is supplied by the manager.
- **`DaisyGlobalSizeSubscription` was removed.** Its behaviour is now part of `FlowerySizeManager`.
- **Dimmed text uses brushes instead of `Opacity`:** `DaisyStat` titles and descriptions, disabled `DaisyMenu` items, breadcrumb separators and last items, and the labels, hints, helper texts, counters and watermarks of `DaisyInput`, `DaisyTextArea` and `DaisyPasswordBox` are colored with `DaisyBaseContentMutedBrush`, `DaisyBaseContentSubtleBrush` and `DaisyBaseContentDisabledBrush`. `DaisyBreadcrumbs.SeparatorOpacity` now defaults to `1`. Styles that overrode the previous `Opacity` setters need to set the new brushes instead.
- **Soft buttons changed their look:** every variant now draws a tinted surface and a translucent border from `DaisyButton<Variant>SoftBrush`, `SoftBorderBrush` and `SoftHoverBrush`; the Primary soft brush tints with the primary color instead of `DaisyBase200`. Palettes that override `DaisyButtonPrimarySoftBrush` keep working; add the new brushes to customize the other variants.
- **Menu titles are styled differently:** `Classes="menu-title"` renders in the primary brush, bold, with a bottom divider, at the secondary font size of the menu's `Size`, instead of a 40% opaque 12 px label.

### Added

- `DaisyAccordion` and `DaisyAccordionItem` got a `Size` property with `DaisyAccordion*Padding` and `DaisyAccordion*HeaderMinHeight` tokens; the accordion forwards its size to items that have no explicit `Size`.
- `DaisyStat` got `Size`, `ValueFontSize` and `LabelFontSize` with `DaisyStat*ValueFontSize` tokens; the template binds its text to these properties so styles can override them.
- `DaisyBreadcrumbs` got `Size` and `SeparatorBrush`; separators and icons follow the control font size.
- `DaisyBadge` got an `ExtraLarge` size with `DaisyBadgeExtraLarge*` tokens.
- `DaisyButton.EffectiveIconMargin` places the icon-to-text gap on the icon side that faces the content.
- Muted text brushes are documented in `THEMING.md`; `FlowerySizeManager.md` describes the registry, `DesignTokens.md` lists the new token values.

### Changed

- `DaisyInput` takes its text and label sizes from the Primary and Secondary tiers of `FlowerySizeManager.GetFontSizeForTier` instead of private values.
- `RefreshAllSizes()` walks every open top-level window (desktop lifetime windows, single-view main view and `MainWindow`) instead of `MainWindow.Content` only; setting `MainWindow` is optional.
- The Gallery no longer applies the global size itself; its sidebar width follows the size tier via `FlowerySizeManager.GetSidebarWidth`.

### Fixed

- An explicit `Size` on `DaisyCard`, `DaisyPagination` and `DaisyButtonGroup` survived start-up but was overwritten by the first global tier change.
- The global size could get stuck after the first `ApplySize()` because propagated values counted as explicit.
- Buttons with a unified icon and text sat above the vertical center because the content grid applied its row spacing to the unused second row.
- The Gallery overwrote sizes set explicitly in example XAML, such as the ExtraSmall badge.
- `DaisyNumberFlow` digits were invisible inside the neutral digit boxes in themes with a dark neutral and dark base content color; the new `DigitForeground` property uses the neutral content brush while `ShowDigitBoxes` is on.
- `DaisyMenu.md` explains that item content with its own `Foreground` does not follow the selection color.

## [3.4.0] - 2026-09-14

### Added

- Added `DaisyTabs.HeaderTrailingContent` and `HeaderTrailingContentTemplate` for actions beside tab headers, with a configurable margin and reserved layout space.
- Added `DaisyTabsHeaderButtons` with optional navigation buttons, a localized view menu, an active-view check mark, and events and commands for application actions.
- Added the cancellable `ViewMenuOpening` event to load views and check permissions before the menu entries are built.
- Added `DaisyTabs.ShowHeaderButtons` and the `HeaderButtons` accessor for a built-in button group. Custom trailing content takes precedence.
- Added Gallery examples and control documentation for header content and view selection.

## [3.3.0] - 2026-09-13

### Breaking Changes

- **Smaller radio, checkbox, and toggle indicators:** `DaisyRadio`, `DaisyCheckBox`, and `DaisyToggle` now use smaller dimensions across all size tiers. Existing layouts that depend on the previous dimensions may break or need style adjustments.
- **Migration:** Review fixed dimensions, spacing, label alignment, and existing style overrides. Adjust `Size` or override the relevant indicator tokens/styles where your application requires specific dimensions. Setting the same `Size` as before does not preserve the old dimensions.
- **Theme color corrections:** Multiple themes now use adjusted foreground and border colors to improve readability. These changes affect the appearance of buttons, text, icons, and borders. Review custom color overrides and applications that depend on the previous palette values.

### Added

- Added `DaisyThemeManager.ExcludedThemes`, `HideTheme`, `ShowTheme`, and `IsThemeVisible` for startup and runtime visibility control. Both theme dropdowns refresh automatically; hidden themes remain available for direct application.
- Added `PreferredThemes` for multiple default preferred entries and `AddTheme(originalName, displayName, preferred)` on the manager and both dropdowns. Standard and product themes can be mixed without replacing the existing lists.
- Theme entries support display aliases and multiple preferred entries. Preferred entries appear first, with each group sorted by display text. Selection still uses the original theme name.
- Local dropdown overrides take precedence over global settings for the same original name. `RemoveThemeOverride` restores the inherited entry without applying a theme or unregistering it.
- Added a non-selectable separator between preferred and normal entries. Clicking it does not change selection or close the popup; keyboard navigation is unchanged.
- Added a mixed-theme gallery example and documentation for global configuration, local overrides, runtime changes, and resetting the lists.
- Added the manual iOS Gallery Simulator workflow to build the ARM64 simulator app on macOS and capture selected gallery sections in Light and Dark themes. Workflow artifacts include screenshots, the simulator app, and diagnostic logs.

### Changed

- Checkboxes, radio buttons, and toggles use compact indicators and size-tier label fonts. Their global size is a fallback below application styles, bindings, and local values; opt-out branches remain independent.
- Selection-control labels and indicators scale together from the current size-tier resources. Font scaling no longer writes a fixed local `FontSize`.
- Both theme dropdowns use a shared resolver for additions, exclusions, ordering, previews, and group separators. Bound item collections remain live during filtering, collection updates, and source replacement; collection subscriptions follow attachment and detachment.

### Fixed

- Radio buttons and toggles now have explicit ExtraLarge styling instead of falling back to Medium, so Large is no longer bigger than ExtraLarge.
- Toggle knob positions follow the current track bounds instead of fixed offsets.
- Checkbox, radio, and toggle label rows provide a continuous click target around their compact indicators.
- `DaisyThemeController` checkbox mode follows the global or explicit size and scaling, using the compact checkbox tokens with a larger click area.
- Black-theme Primary, Secondary, and Accent text uses the readable Default foreground in Outline, Dash, and Soft buttons and in `DaisyIconText`. Link buttons also use the corrected foreground; filled-button colors remain unchanged.
- Coffee-theme Secondary and Accent foregrounds use lighter teal and blue shades in Outline, Dash, and Soft buttons and in `DaisyIconText`.
- Cupcake-theme Primary, Secondary, and Accent foregrounds use darker turquoise, rose, and burnt-orange shades in Outline, Dash, and Soft buttons and in `DaisyIconText`. Primary Link text follows the same adjustment.
- Dark-theme Primary foreground uses a lighter violet in Outline, Dash, Soft, and Link buttons and in `DaisyIconText`.
- Lemonade-theme Accent foreground uses a darker mustard shade in Outline, Dash, and Soft buttons and in `DaisyIconText`.
- Luxury-theme Secondary and Accent foregrounds use lighter blue and mauve shades in Outline, Dash, and Soft buttons and in `DaisyIconText`.
- Pastel-theme Primary and Secondary foregrounds use darker muted purple and pink shades in Outline, Dash, and Soft buttons and in `DaisyIconText`. Primary Link text follows the same adjustment.
- Retro-theme Primary and Secondary foregrounds use darker red and green shades in Outline, Dash, and Soft buttons and in `DaisyIconText`. Primary Link text follows the same adjustment.
- Smooth-theme Base300 uses a lighter grey so dropdown borders, separators, and other elements using this resource are visible against its near-black backgrounds.
- Wireframe-theme Primary, Secondary, and Accent foregrounds use dark grey in Outline, Dash, and Soft buttons and in `DaisyIconText`. Primary Link text follows the same adjustment.

## [3.2.3] - 2026-09-12

### Fixed

- Business-theme Primary buttons use white text, matching Error buttons, including Outline, Dash, Soft, and Link styles. Outline and Dash fill on hover; Soft keeps its tinted background.
- Disabled filled Primary buttons in Business retain white text on a muted blue background without changing enabled or command state.
- Selected tree nodes in Business use white header text and chevrons on dark blue, including hover and pressed states.

### Added

- Added a native tree selection example to the gallery navigation page.

## [3.2.2] - 2026-09-11

### Fixed

- `DaisyTabs` now measures string tab headers with the tab's current `FontWeight`. Selected `None` tabs use SemiBold for both measure and render, so bold titles no longer clip on the right.

## [3.2.1] - 2026-09-04

### Fixed

- Disabled checked `DaisyCheckBox` controls now retain their variant fill so the check mark remains visible; only disabled unchecked boxes use the grey background.

## [3.2.0] - 2026-09-02

### Added

- `DaisyThemeManager.TryCreatePalette` and `GetPaletteFactory` expose the factory passed to `RegisterTheme`.
- `DaisyThemeManager.AvailableThemesChanged` fires when `RegisterTheme` adds a new theme name. Built-in themes raise it only when `NotifyForInternalThemesChanged` is true (default false).
- Added a runtime test that registers a Corporate copy with `Base200`/`Base100` set to `#F0F0F0`.
- The test asserts `AvailableThemesChanged` fires and the dropdown swatch shows the new color.

### Fixed

- `DaisyThemeDropdown` preview swatches now use the registered palette factory instead of a built-in AXAML URI, so custom themes show the correct colors.
- Themes registered after the first dropdown is created now appear in existing dropdowns.

## [3.1.1] - 2026-08-30

### Added

- Added Undo and Redo buttons to `DaisyColorPickerDialog`.
- Added a dialog-local history that stores the latest 50 color values.

### Fixed

- Color slider and hexadecimal input changes now update the new-color preview and the value returned by OK.

## [3.1.0] - 2026-08-08

This release completes the Kanban review and moves assignee data ownership to host applications.

### Added

- Added `FlowKanbanAssignee`, `IFlowKanbanAssigneeAdapter`, and `FlowKanbanAssigneeAdapter` for direct data, asynchronous callbacks, and single-ID resolution.
- Added `AssigneeAdapterFailed` reports for assignee load and resolution errors.
- Added the [complete Kanban feature overview](Flowery.NET.Kanban/FEATURES.md) with plain guidance for the assignee API.

### Changed

- Replaced the board-facing user-provider API with `AssigneeAdapter`. Host applications must supply assignee metadata and own external account integration.
- Host applications now own external identity, authentication, authorization, account mapping, and token storage.
- Preserved case-sensitive assignee IDs exactly in filters, task editing, resolution, and persisted board data.
- Kept avatars and roles as display metadata. Roles do not grant authorization in FlowKanban.
- Consolidated repeated column surfaces and shared layout behavior across standard, compact, and swimlane templates.

### Fixed

- Prevented older assignee loads and delayed layout work from replacing newer state after refresh, adapter replacement, or control unload.
- Reported adapter exceptions without removing saved assignments or current display metadata.
- Returned storage errors for board settings, local users, identity links, and token operations. Failed mutations now restore their previous state.
- Centered toolbar icons and aligned equal-sized buttons with the section, zoom, and archive controls.
- Collapsed columns release their content area, resize handles keep correct geometry, and dialog scrollbars do not cover controls.
- Removed the extra Scheduling divider and made date fields follow the Windows regional order.
- Made `DaisyCollapse` headers toggle on pointer press so the release interval no longer affects expansion.
- Improved semantic UI Automation patterns and values for Kanban controls and dialogs.

## [3.0.0] - 2026-08-02

`Flowery.NET.Kanban` is a reusable companion package for embedding complete task-board workflows in Avalonia applications. It combines the board UI, models, dialogs, persistence, localization, and accessibility semantics and integrates with the Flowery.NET theme and controls.

### Kanban main features

- Standard, compact, and swimlane layouts with adaptive sizing, zoom, and collapsible and resizable columns.
- Rich task editing for priorities, assignees, tags, scheduling and due dates, progress, subtasks, blocked state, and archive history.
- Task and column drag-and-drop and reordering, keyboard shortcuts, and optional undo/redo command history.
- Search and advanced filters, column and swimlane WIP limits, multi-selection, bulk operations, board statistics, and automatic archiving.
- Board home and management workflows for boards, columns, tasks, settings, users, archive, statistics, filtering, and keyboard help.
- JSON import/export, pluggable board persistence, debounced autosave, and scoped board and per-user settings for desktop and browser hosts.
- Localization for 12 languages and semantic UI Automation support for boards, columns, cards, tool buttons, and form controls.

### Added

- Added the `Flowery.NET.Kanban` companion package as a native Avalonia port of the complete `Flowery.Uno.Kanban` project.
- Added a Gallery example and behavior coverage for Kanban defaults, filtering, selection, movement, WIP enforcement, persistence, layout, archive, drop-index behavior, and measured Uno/Avalonia control geometry.
- Added UI Automation coverage for composite core inputs, Number Flow, icon-only navigation/value actions, Kanban board landmarks, cards, columns, tool buttons, and form inputs.

### Changed

- Raised every project to .NET 10 and the repository/package version to `3.0.0`.
- Added the Kanban project to the solution, Gallery hosts, tests, and documented build entry points.
- Disabled Avalonia build telemetry in the local build scripts via the official `AVALONIA_TELEMETRY_OPTOUT` environment variable.

### Refactored

- Consolidated repeated Kanban control, dialog, resource, visual-tree, dispatcher, layout, and property patterns into shared helpers and reused Flowery.NET controls and services where applicable.
- Centralized scoped state-storage key composition in the core library for reuse by Kanban board and per-user settings persistence.
- Centralized propagation of UI Automation name, help text, label, required state, and caller-provided IDs from composite controls to their focusable children.

### Fixed

- Matched Uno button heights, fonts, padding, icon metrics, and square/circle sizing in the shared core theme; runtime layout tests now measure natural text-button widths, equal Kanban tool-button sides, alignment, and icon centering.
- Registered Kanban localization resources when the assembly loads and made unresolved application localization keys fall back to registered library resources, preventing raw `Kanban_*` keys in the Gallery.
- Prevented board filtering from looking up template parts through a detached parent name scope while item containers are being cleared.
- Added the missing localized `Common_*` resources used by Kanban actions so automation names and visible labels no longer expose raw keys such as `Common_Delete`.
- Pinned workflow action references to immutable commit SHAs, reduced workflow token permissions, and added weekly Dependabot coverage for GitHub Actions.
- Prevented release workflow command injection by validating supported inputs and passing user-provided values through environment variables instead of interpolating them into shell scripts.
- Restricted Python maintenance tools to repository paths and replaced incomplete HTML-comment regular expressions with multi-line-aware scanners.

## [2.3.2] - 2026-07-22

### Added

- FlowerySizeManager: Added `GetControlHeight(DaisySize)` returning the standard single-line control height per Daisy size (24/28/32/34/36 px) as the code-side counterpart of the `DaisySize*Height` tokens, as a basis for runtime-dynamic control heights.

### Changed

- DaisySelect: Reduced the right padding of all three size variants (Medium/Small/ExtraSmall) from 30/26/22 to a uniform 8 px to remove dead space right of the text.

### Fixed

- DaisyCheckBox: The checkbox box now centers vertically within its row instead of sticking to the top.
- DaisyTable: Star-sized columns no longer produce Infinity sizes when measured with infinite available width (e.g. inside a ScrollViewer with an Auto horizontal scrollbar), which previously invalidated the measure pass.
- Flowery.Capture.NET: Replaced the obsolete `Bitmap.Save(Stream)` overload in `FallbackScreenCapture` with `Save(Stream, PngBitmapEncoderOptions.Default)`, resolving the CS0618 build warning without changing the PNG output.

## [2.3.1] - 2026-07-22

### Added

- DaisyTabs, DaisyButton, DaisyMenu, and DaisyIconText: Added WinForms-style mnemonic display (`&` marks the access character with underline, `&&` is a literal `&`) via `DaisyMnemonicText` / `FloweryMnemonicHelpers`. Display only; applications handle Alt+key themselves.

## [2.3.0] - 2026-07-09

### Added

- DaisyButton and DaisyIconText: Added platform-neutral `IconSymbol` and custom `IconData` APIs with flexible placement and automatic sizing; added `DaisyLoginButton` with 15 localized brand presets, gallery examples, documentation, and tests.

### Changed

- Upgraded Avalonia package references across the library, gallery, desktop, browser, Android, iOS, capture, and test projects from `12.0.4` to `12.1.0`.

## [2.2.0] - 2026-07-04

### Added

- DaisyLoading: Added 14 business-themed loading variants: `PrinterOutput`, `PaperShredder`, `SignaturePen`, `DocumentScan`, `FolderSync`, `MailReceive`, `PhoneRing`, `CoinStack`, `InvoicePaid`, `PiggyBank`, `PieChartFill`, `TrendLine`, `ClockSpin`, and `CoffeeCup`.
- DaisyLoading: Added 11 Win95 retro loading variants with deliberately chunky, stepped animations: `Win95Defrag`, `Win95Download`, `Win95Install`, `Win95ScanDisk`, `Win95Hourglass`, `Win95DialUp`, `Win95Solitaire`, `Win95PrintQueue`, `Win95FindComputer`, `Win95Startup`, and `Win95StartupColor` (Windows flag colors).
- Gallery App: Added examples for all 25 new loading variants in the Business and Win95 Retro sections of the Loading page.
- Gallery App: Added a dedicated DaisyDivider Glow animation demo.

### Fixed

- FloweryComponentSidebar: Fixed clearing the search text so the full component list is restored after filtering.
- FloweryComponentSidebar: Fixed unreadable text while pressing sidebar items in themes such as Corporate.
- FloweryComponentSidebar: Fixed the restored last-viewed sidebar item not being marked as selected on gallery startup.
- Gallery App: Fixed the Toggle demo's Accent variant being mislabeled and sized as Large.
- Text input controls: Fixed unreadable selected text in themes such as Lo-Fi by using base selection colors for editable text controls.
- DaisyInput: Fixed size variants so input height and placeholder text size differ correctly in the gallery.
- DaisyOtpInput: Fixed OTP slot sizing after Avalonia 12 so verification-code examples fit inside their card.
- DaisyButton: Fixed neutral outline colors so Tag Picker chips remain visible without hover.
- DaisyRadio: Fixed the keyboard focus indicator and changed checked radios to use an inner dot.
- DaisyDivider: Replaced the Glow divider animation with timer-based opacity updates to avoid runtime exceptions.
- DaisyTextRotate: Replaced fade transition animations with timer-based opacity updates.
- FloweryAnimationHelpers: Replaced reusable control animations with timer-based interpolation.
- DaisyLoading: Fixed the MatrixRain animation so dots fade out at the bottom and restart from the top instead of visibly traveling back up.
- Gallery App: Fixed the Loading and Progress pages not following theme changes at runtime by binding section card backgrounds dynamically instead of resolving the brush once at construction.
- Gallery App: Removed the duplicated Loading animations section from the Feedback page; the dedicated Loading page now covers all variants.

## [2.1.0] - 2026-06-23

### Added

- **DaisyGlass**: Added Liquid Glass optics for SkiaSharp mode with `GlassDepth`, `GlassCurvature`, `GlassBend`, and `GlassDispersion` properties.
- **Gallery App**: Added a dedicated DaisyGlass Liquid Glass demo section and sidebar entry.
- **Documentation**: Added Liquid Glass setup guidance and credits for the upstream `liquid-glass` reference implementation.

### Changed

- **DaisyGlass**: Separated SkiaSharp rendering from bitmap capture mode so SkiaSharp no longer starts the capture pipeline.
- **DaisyGlass**: Bitmap capture blur now follows the `GlassBlur` property instead of a fixed template blur radius.

## [2.0.8] - 2026-06-17

### Changed

- Bumped Avalonia package references across the library, gallery, desktop, browser, Android, iOS, capture, and test projects to `12.0.4`.
- Updated supporting dependency packages: `Microsoft.NET.Test.Sdk` to `18.6.0`, `coverlet.collector` to `10.0.1`, and `Microsoft.Extensions.DependencyInjection.Abstractions` to `10.0.9`.

## [2.0.7] - 2026-06-06

### Added

- **DaisyLoading**: Added segmented battery loading variants for charging and emptying states.
- **DaisyLoading**: Added directional traffic-light loading variants for up, right, down, and left cycles.
- **Gallery App**: Added examples for the new battery and traffic-light loading variants, including `DaisyIndicator` marker scenarios.
- **Gallery App**: Improved the browser Loading page by routing it to a dedicated view that loads later animation groups as they near the viewport.

## [2.0.6] - 2026-05-14

### Fixed

- Fixed build_all.ps1 script to use the current .NET 10 Android target framework.
- Added Android APK generation to gallery release workflows.
- Restored native WebAssembly linking for the Browser gallery build.
- Removed the unnecessary direct `System.Text.Json` package reference from the core library.

## [2.0.5] - 2026-05-14

### Fixed

- Fixed the Android gallery deployment script and documentation to use the current .NET 10 Android target framework.

## [2.0.4] - 2026-05-09

### Fixed

- Fixed custom border and content font handling for `DaisyRadio`, `DaisyCheckBox`, `DaisyToggle`, and `DaisyTagPicker`.

## [2.0.3] - 2026-05-07

### Fixed

- Fixed custom border brush and thickness handling for `DaisyRadio`, `DaisyCheckBox`, `DaisyToggle`, and `DaisyTagPicker`.

## [2.0.2] - 2026-05-07

### Changed

- Bumped stable NuGet package patches for Avalonia 12, `System.Text.Json`, and test tooling.

## [2.0.1] - 2026-05-01

### Changed

- Bumped stable dependency patches for Avalonia 12, .NET 10 packages, test tooling, and Android splash screen.
- Replaced obsolete gallery example `Watermark` usages with `PlaceholderText`.

## [2.0.0] - 2026-04-07

### Changed

- Upgraded the full Flowery.NET stack from Avalonia 11.x to Avalonia `12.0.0`, including the core library, gallery hosts, capture project, and headless test project.
- Raised the main `Flowery.NET` package target framework from `netstandard2.0` to `net8.0` to match Avalonia 12's supported target frameworks.
- Updated gallery platform targets for Avalonia 12 compatibility, including Android to `net10.0-android36.0` with `minSdkVersion` 23 and iOS to `net10.0-ios26.0`.
- Migrated the Android gallery host to Avalonia 12's new Android application startup pattern.
- Removed the obsolete `Avalonia.Diagnostics` package reference from the gallery because it is no longer shipped for Avalonia 12.
- Updated the test project to xUnit v3-compatible package references and executable test host settings so `dotnet test` continues to work with `Avalonia.Headless.XUnit` 12.

### Fixed

- Updated code for Avalonia 12 API changes, including focus event args, metadata attributes, clipboard/input namespace usage, and visual root/top-level checks.
- Fixed Avalonia 12 XAML/style compatibility issues in the theme and gallery example files, including compiled binding handling and template-relative bindings.

## [1.9.2] - 2026-03-13

### Changed

- Bumped Avalonia package references across the library, gallery, desktop, browser, capture, and test projects to `11.3.12`, including `Avalonia.Skia`, `Avalonia.Desktop`, `Avalonia.Browser`, `Avalonia.Diagnostics`, `Avalonia.Fonts.Inter`, `Avalonia.Headless`, `Avalonia.Headless.XUnit`, and `Avalonia.Themes.Fluent`.
- Bumped `System.Text.Json` to `10.0.3`.
- Updated test infrastructure packages: `Microsoft.NET.Test.Sdk` to `18.3.0` and `coverlet.collector` to `8.0.0`.

## [1.9.1] - 2026-02-08

### Changed

- **Theme Controls**: Exposed `IsCurrentThemeDark` as a read-only pass-through to `DaisyThemeManager.IsCurrentThemeDark`.
- Bump Avalonia NuGet refs to 11.3.11 from 11.3.10.
- Centralize version metadata in Directory.Build.targets. Keeping it in lib project for workflows, though.

## [1.9.0] - 2026-02-07

### New

- **DaisyClock**: New multi-mode time control with Clock, Timer, and Stopwatch modes; supports segmented/flip/text display styles, labels, 12h/24h formatting, and lap support.
- **DaisyPasswordBox**: New themed password input with reveal toggle, label modes (including floating), helper text, validation states, and icon slots.
- **DaisySlideToConfirm**: New drag-to-confirm interaction control with variant colors, depth styles, auto-reset behavior, and completion events.
- **DaisyIconText**: New reusable icon+text composition control with placement, size, spacing, and variant support.
- **DaisyPatternedCard**: New decorative card with pattern backgrounds and ornaments, backed by new pattern assets and rendering helpers.
- **DaisyProductThemeDropdown**: New dropdown for product-specific palettes with runtime theme registration via `DaisyThemeManager`.
- Added foundational helper utilities for lifecycle wiring, alarms/timers, slide transitions/effects, path/color helpers, and pattern loading/tiling.

### Changed

- **DaisyThemeManager / Theming**: Extended to support runtime theme registration and palette factories, including a large generated product palette catalog.
- **DaisyLoading**: Expanded with business and retro Win95 animation families, increasing overall variant coverage.
- **DaisyStatusIndicator**: Refactored into partial classes and expanded with glyph-driven variants (battery, traffic lights, wifi/cellular signal) plus richer motion/effect styles.
- **DaisyCarousel**: Refactored to internal slide container architecture with improved navigation, slideshow modes, and transition options.
- **DaisyDrawer**: Added responsive/overlay behavior tuning, swipe interactions, and improved `SplitView` sync compatibility.
- **DaisyPagination**: Added generated page ranges (`TotalPages`, `MaxVisiblePages`, centering), optional nav/jump buttons, ellipsis logic, wheel navigation, and press-and-hold repeat.
- **DaisyExpandableCard**: Added batteries-included content mode, configurable animation duration, and improved expansion shaping behavior.
- **DaisyButtonGroup**, **DaisyDivider**, **DaisyIndicator**, **DaisyJoin**, **DaisySteps**, **DaisyTabs**, and **DaisyCountdown** received substantial feature parity, tokenization, and behavior updates.

### Gallery App

- Added and expanded demos across Actions, Cards, Data Display, Data Input, Divider, Feedback, Layout, and Navigation example pages.
- Added gallery coverage for newly ported controls and expanded Status/Loading/interactive scenarios.
- Updated gallery sidebar/category metadata and added refreshed visual assets (including new banner artwork).

### Localization

- Synced and expanded localization keys across all supported languages in both library and gallery resources (`ar`, `de`, `en`, `es`, `fr`, `he`, `it`, `ja`, `ko`, `tr`, `uk`, `zh-CN`).

### Documentation

- Updated theming and localization guides (`THEMING.md`, `LOCALIZATION.md`).
- Updated LLM-facing docs for control behavior/token changes and added new docs for `DaisyClock`.

## [1.8.0] - 2025-12-20

### New

This is planned to be last v1.x release and will be kept stable.
Further development will go into upcoming `alpha` branch.
At least that's the plan. Happy holidays 2025!

### Changed

- Used NuGet packages versions updated, e.g. for Avalonia UI.

### Fixed

- **DaisyPopover / DaisyDropdown / DaisySelect**: Fixed shutdown-time binding warnings caused by `Popup.MinWidth` bindings to trigger `Bounds.Width` during teardown.

## [1.7.2] - 2025-12-19

### Fixed

- **Gallery App**: Improved Avatar examples so content scales with the avatar (removed hardcoded icon sizes); placeholder and avatar-group demos now participate in global size scaling.
- **Gallery App**: Card Stack demo now hides navigation buttons when there is no previous/next card.
- **Gallery App**: Fixed clipping in `Card` demo on Android.
- **Gallery App**: Fixed `Contribution Graph` sizing to work on narrow Android screens.
- **DaisyAvatar**: Avatar content now scales correctly with global size tiers (FontSize mapped via design tokens)
- **DaisyCollapse**: Now participates in global size tiers (added `Size` property + theme uses design tokens for sizing)
- **DaisyButtonGroup / DaisyJoin / DaisyDock**: Fixed FluentTheme hover state overriding joined segment borders (borders/dividers “disappearing”) by targeting `ContentPresenter#PART_ContentPresenter` in scoped styles
- **DaisyList**: Fixed row hover divider contrast and embedded icon-button hover feedback to prevent flicker/inconsistent hover states
- **DaisyNumberFlow**: Fixed Browser/WASM button-hold repeat causing flickering/skipped digits by preventing repeat from outpacing the animation and normalizing animation step timing

### New

- **DaisyButtonGroup**: New segmented button-group container for joined buttons and non-clickable parts (counters/labels), with size/variant/shape options and optional auto-selection.

![DaisyButtonGroup Examples](https://tobitege.github.io/Flowery.NET/images/DaisyButtonGroup.png)

## [1.7.1] - 2025-12-18

### Fixed

- **Binding Errors**: Fixed runtime binding errors when using converters with structural types
  - `DaisyInput`/`DaisyMaskInput`: Fixed `Margin` binding to `StartIcon` that incorrectly used `ObjectConverters.IsNotNull` (returns `bool`) with a `ConverterParameter` expecting `Thickness` output
  - `ScaleExtension`: Fixed `Padding`/`Margin` bindings to `ScaledValue` failing because `double` cannot auto-convert to `Thickness`
- **Gallery App**: Global Size selection is now remembered across restarts (persisted like Theme/Language); renamed `ThemeSettings.cs` to `GallerySettings.cs`
- **DaisyToast**: Fixed default transparent toast container background which could make toast content unreadable depending on what's behind it

### New

- **DaisyNumberFlow**: New high-quality numeric display with individual digit scrolling animations
  - Smooth, granular animation: only changed digits are animated
  - Fully locale-aware: supports all standard .NET format strings (C2, P0, N2, etc.)
  - Configurable easing and duration
  - WASM-compatible manual interpolation for consistent performance
- **FloweryConverters**: Added new converter utilities in `Flowery.Services`
  - `NullToThicknessConverter`: Returns a `Thickness` from `ConverterParameter` when value is not null, zero otherwise
  - `DoubleToThicknessConverter`: Converts a `double` to a uniform `Thickness`

![DaisyNumberFlow Example](https://tobitege.github.io/Flowery.NET/images/DaisyNumberFlow.png)

### Enhanced

- **ScaleExtension**: Now automatically detects when the target property type is `Thickness` (Padding, Margin, etc.) and applies `DoubleToThicknessConverter` internally

### Design Tokens

- **Font Size Tiers**: Added comprehensive typography scale to `DaisyTokens.axaml`
  - `DaisySize{Size}SecondaryFontSize`: For hint text, helper text, captions (~0.8x of primary)
  - `DaisySize{Size}TertiaryFontSize`: For very small captions, counters (~0.7x of primary)
  - `DaisySize{Size}HeaderFontSize`: For section titles, headings (~1.4x of primary)
- **FlowerySizeManager.ResponsiveFont**: New attached property for responsive font sizing
  - Tiers: `Primary`, `Secondary`, `Tertiary`, `Header`
  - Usage: `<TextBlock controls:FlowerySizeManager.ResponsiveFont="Primary" />`
  - Automatically subscribes to `SizeChanged` event and updates font size programmatically

### Gallery App

- **Responsive Example Descriptions**: All example section descriptions now scale with the global size selector using `ResponsiveFont` attached property

### Documentation

- **FlowerySizeManager.md**: New dedicated documentation for global size management
  - API reference, attached properties (`IgnoreGlobalSize`, `ResponsiveFont`)
  - Custom control integration patterns
  - Comparison with FloweryScaleManager
- **SizingScaling.md**: Added "Responsive Font for TextBlocks" section
  - Documents the `ResponsiveFont` attached property
  - Explains why DynamicResource doesn't work for this use case
- **DesignTokens.md**: Updated font size documentation with attached property usage

### Refactored

- **Localization**: Centralized supported languages list to eliminate code duplication
  - `FloweryLocalization.SupportedLanguages`: Public static list of all language codes
  - `FloweryLocalization.LanguageDisplayNames`: Public dictionary of native display names
  - `SidebarLanguage.CreateAll()`: Factory method using centralized data
  - Gallery app now consumes library's list instead of hardcoding languages
  - Updated LOCALIZATION.md with new API documentation

## [1.7.0] - 2025-12-18

### New

- **DaisyContributionGraph**: New GitHub-style contribution heatmap control (7×53 grid) with month/day labels, tooltips, and legend
  - Added `HighlightMonthStartBorders` option to accent the 1st of each month with a secondary border
- **DaisyOtpInput**: New multi-slot verification-code/OTP input
  - Features animated focus transitions and auto-advance support
  - Supports custom separators and grouping
- **DaisyPopover**: New Popup-based popover control for rich hover/click content
- **DaisyDropdown**: New menu-style dropdown (Popup + DaisyMenu) for action menus
- **DaisyCopyButton**: New copy-to-clipboard button with temporary success state
- **DaisyTagPicker**: New multi-select chip/tag picker
- **DaisyAnimatedNumber**: New animated numeric display control (slide transition on value changes)
- **DaisyExpandableCard**: New card control that expands to reveal a secondary content area with smooth width animation
- **TypewriterBehavior**: New behavior for sequential character reveal animations
- **ScrollRevealBehavior**: New behavior for viewport-aware reveal animations
- New controls inspired by [SmoothUI](https://github.com/educlopez/smoothui)

### Enhanced

- **DaisyTagPicker**: Refactored to a templated control matching "Animated Tags" UI
  - Separates selected tags into a distinct, bordered area with "remove" icons
  - Keeps available tags in a separate list with "add" icons
  - Added `Title` property for the selected tags section
- **DaisyInput**: Implemented high-fidelity "Floating" label interaction (`LabelPosition="Floating"`)
  - Features an "identity clone" start state (matches watermark size/position) with instant style snap and delayed smooth float animation
  - Added `:hastext` pseudo-class for state tracking
  - Added dedicated Design Tokens for floating input heights to ensure consistent vertical headroom
- **DaisyProgress**: Added smooth width transitions for value updates
- **WaveTextBehavior**: Added true per-character ripple effect using `IsPerCharacter="True"` and `StaggerDelay` support
- **RevealBehavior**: Added `ManualTriggerOnly` property to prevent auto-triggering (essential for ScrollReveal integration)

### Gallery App

- Added/updated examples for Contribution Graph, OTP Input, Tag Picker, Copy Button, Popover, Dropdown Menu, and Animated Number
- **Interactive Demos**: Added new live examples for Floating Labels, Animated Progress (slider-driven), and Per-Character Wave text effects
- Contribution Graph example includes a toggle to enable/disable month-start border highlighting
- Added a SmoothUI “Phototab” recipe example built from `DaisyTabs`
- **Showcase (Eye Candy)**: Added new high-fidelity interaction demos:
  - **Expandable Cards**: Interactive card grid that expands to detail view
  - **Power-Off Slide**: Smooth slide-to-confirm interaction pattern
  - **Typewriter Text**: Sequential text reveal animation
  - **Scroll Reveal**: Elements that animate into view as they enter the scroll viewport
  - **Figma Comment**: Interactive expandable comment bubble recipe
  - **Card Stack**: Stacked card interface with depth effects and navigation

### Design Tokens

- Added new `DaisyInputFloating*Height` tokens to `DaisyTokens.axaml` for floating label headroom
- Updated `DesignTokens.md` documentation with new height references

## [1.6.0] - 2025-12-17

### New

- **ScaleExtension**: New markup extension for responsive scaling with minimal XAML (`Flowery.Services`)
  - Semantic presets: `FontTitle`, `FontBody`, `SpacingMedium`, `CardWidth`, etc. (24 built-in presets)
  - Automatic window size detection - no more verbose `$parent[Window]` bindings
  - Usage: `<TextBlock FontSize="{services:Scale FontTitle}"/>` instead of long converter bindings
  - Supports custom values: `{services:Scale 24,12}` for base 24, min 12
- **FloweryScaleConfig**: Configuration for scale presets
  - Override preset values at app startup: `FloweryScaleConfig.SetPresetValues(FloweryScalePreset.CardWidth, 450)`
  - Adjust reference dimensions (default: 1920×1080 HD)
  - Adjust minimum scale factor (default: 0.5)
- **FloweryScaleConverter**: Proportional scaling converter for advanced scenarios
  - Real-time continuous scaling as window resizes (unlike discrete breakpoints)
  - Configurable `ReferenceWidth`, `ReferenceHeight`, `MinScaleFactor` properties
- **DaisyButton**: Added `IconLeft`, `IconRight`, and `IconSpacing` properties
  - Place icons alongside button text without manual StackPanel wrappers
  - Icons auto-hide when null, auto-show when set
  - `IconSpacing` controls gap between icons and content (default: 6px)
  - Usage: `<controls:DaisyButton Content="Add"><controls:DaisyButton.IconLeft><PathIcon .../></controls:DaisyButton.IconLeft></controls:DaisyButton>`
- **LocalizeExtensionBase**: Abstract base class for localization markup extensions
  - Apps inherit and plug in their localization source via `GetLocalizedString()` and `SubscribeToCultureChanged()`
  - Eliminates boilerplate code duplication across projects
  - Flowery.NET and Gallery now use this base class
- **FloweryLocalization.CustomResolver**: New extensibility point for app-specific localization
  - Apps can set `FloweryLocalization.CustomResolver = MyAppLocalization.GetString` to provide translations for library controls
  - Enables `FloweryComponentSidebar` to display localized sidebar item names from the consuming app
  - Library's internal keys (`Size_*`, `Theme_*`, `Accessibility_*`) remain unaffected
- **FlowerySizeManager**: New FlowerySizeManager service for app-wide size control (ExtraSmall to ExtraLarge)
- **DaisySizeDropdown**: Standalone control with localized size names (12 languages)
  - New `SizeOptions` property for full customization
  - `SizePreviewInfo.IsVisible` to hide unwanted sizes
  - `SizePreviewInfo.DisplayNameOverride` for custom labels (overrides localized text)
  - Example: Show only "Compact", "Normal", "Large" instead of all 5 sizes
- IgnoreGlobalSize attached property for size demonstration exemptions
- GlobalSizing.md documentation with usage examples
- Gallery applies global size on startup and category navigation
- FloweryScaleConverter.md: Comprehensive documentation covering both ScaleExtension and FloweryScaleConverter
- LocalizeExtensionBase.md: Documentation for creating app-specific LocalizeExtension classes
- **FloweryScaleManager**: Opt-in automatic font scaling for Daisy controls (`Flowery.Services`)
  - Set `services:FloweryScaleManager.EnableScaling="True"` on any container to enable
  - All child Daisy controls (DaisyInput, DaisyButton, DaisySelect, DaisyBadge, etc.) auto-scale their fonts
  - Non-breaking: controls behave normally unless EnableScaling is explicitly enabled
  - `IScalableControl` interface for custom control scaling support
  - `OverrideScaleFactor`: Optional manual zoom override (bypasses window-size calculation)
- **Hebrew Localization**: Added Hebrew (he) as the 12th supported language across both library and Gallery

### Gallery App

- **Scaling Examples**: New showcase page demonstrating `ScaleExtension` with real-world customer details form
  - Address, Contact, Payment, Customer Group, Activity, and Notes cards
  - All elements scale proportionally as window resizes
  - Auto Scaling panel includes Max Scale, optional manual Zoom slider (5% steps), and desktop-only Resolution presets
  - Available Scale Presets reference section with live examples
- **Sidebar Localization**: All sidebar category and item names now display localized text instead of keys
  - Uses `CustomResolver` to provide Gallery-specific translations to `FloweryComponentSidebar`

### Changed

- **LocalizeExtension** (Flowery.NET): Now inherits from `LocalizeExtensionBase`, reducing code duplication
- **LOCALIZATION.md**: Updated to document `LocalizeExtensionBase` pattern and `CustomResolver` for app localization
- Carousel hides left navigation button at 1st, right button on last slide
- **Design Tokens**: Rebalanced Global Size scaling to be text-focused
  - Heights now scale modestly (ExtraLarge: 80→48px, Large: 64→48px, Medium: 48→40px)
  - Button/Input/Tab/Menu padding reduced proportionally to font size growth
  - Result: larger sizes now feel like "bigger text" rather than "bloated boxes with excessive whitespace"

### Fixed

- **DaisyBadge**: Auto Scaling now also scales Height and Padding to prevent clipped text at high zoom
- **DaisyStatusIndicator**: Added Auto Scaling support (scales dot size within EnableScaling regions)
- **DaisyAvatar**:
  - Fixed `HasRing` layout to ensure the ring is circular when shape is Circle (was previously squircle)
  - Added `BorderThickness` and `BorderBrush` bindings to the mask for better separation in groups
- **DaisyAvatarGroup**:
  - Implemented `MaxVisible` logic: automatically collapses overflow items into a "+N" placeholder
  - Fixed vertical stacking issue by ensuring correct ItemsPanel usage
- **Gallery (Desktop)**: Switching away (alt-tab) and back no longer snaps the Scaling demo page scroll to the top

## [1.5.1] - 2025-12-15

### New

- **FloweryResponsive**: New responsive layout helper moved from Gallery to library (`Flowery.Services`)
  - Attached properties: `IsEnabled`, `BaseMaxWidth`, `ResponsiveMaxWidth`, `CurrentBreakpoint`
  - `FloweryBreakpoints` static class with predefined breakpoints (ExtraSmall 430px, Small 640px, Medium 768px, Large 1024px, ExtraLarge 1280px, TwoXL 1536px)
  - Helper methods: `GetBreakpointName()`, `IsAtLeast()`, `IsBelow()`
  - Documentation added to llms-static/ and categorized as Helper on the docs site
- **FloweryComponentSidebar**: Added `SidebarThemeSelectorItem` marker class for theme dropdown rendering
- **Run scripts** added specifically for Android and Desktop for faster iterations

### Changed

- **BREAKING**: Renamed `DaisyComponentSidebar` to `FloweryComponentSidebar` (no original DaisyUI equivalent)
  - Update XAML: `<controls:DaisyComponentSidebar>` → `<controls:FloweryComponentSidebar>`
  - Theme file renamed from `DaisyComponentSidebar.axaml` to `FloweryComponentSidebar.axaml`
- **BREAKING**: `FloweryComponentSidebar` no longer initializes with default categories
  - Callers must now set `Categories` and `AvailableLanguages` properties explicitly
  - Refactored to be a generic, reusable control without hardcoded Gallery-specific data
  - Added `OnCategoriesChanged` handler to support external category assignment
- Gallery: All 12 example views now use `FloweryResponsive` helper for responsive layout behavior
  - Carousel, ChatBubble, Collapse, Diff, Tables now adapt to screen size
  - Tables wrapped in `ScrollViewer` for horizontal scrolling on narrow screens
- FloweryComponentSidebar: Enhanced documentation with language/translation support section

### Gallery App

- Created `GallerySidebarData.cs` with all showcase categories, items, and languages
- Created `GalleryThemeSelectorItem` and `GalleryLanguageSelectorItem` classes
- Updated `MainView.axaml.cs` to initialize sidebar with Gallery-specific data
- Moved theme selector from header to sidebar (above language selector)
- Android version works much better now due to improved responsive layout with content-aware sidebar and title-bar collapsing

### UI/UX Improvements

- Added theme dropdown template to sidebar theme file
- Adjusted margins to prevent dropdown cutoff in sidebar
- Unified font sizes to 12px across sidebar components
- Improved hamburger button styling (`Size="Small"`, `Variant="Ghost"`, 18×18 icon)
- Added smarter responsive breakpoint logic based on content width

### Fixed

- **FloweryComponentSidebar**: Fixed hamburger button not showing on narrow windows
  - Added `OnLoaded` handler to apply responsive layout on initial load
  - Refactored collapse logic to be content-aware, not pixel-based:
    - Collapse if content area would be < 400px
    - Collapse if sidebar takes > 35% of screen width
  - Works on all platforms: desktop resize, mobile orientation, foldables

## [1.5.0] - 2025-12-14

### New

- **Effects Collection** ([Effects](https://tobitege.github.io/Flowery.NET/#Effects)): WASM-compatible UI animation behaviors inspired by [smoothui](https://github.com/educlopez/smoothui)
  - **RevealBehavior**: 5 reveal modes (FadeReveal, SlideIn, FadeOnly, Scale, ScaleSlide) with configurable direction and distance
  - **ScrambleHoverBehavior**: Character scramble effect on hover with progressive reveal
  - **WaveTextBehavior**: Continuous sine wave animation for text
  - **CursorFollowBehavior**: Spring-physics cursor follower with 3 shapes (Circle, Square, Ring) and adjustable opacity
  - Programmatic API for demos: `TriggerScramble()`, `ResetScramble()`, `SetTargetPosition()`, `ShowFollower()`, `HideFollower()`
  - Gallery: Interactive showcase with auto-looping infinity path demo for GIF recording

![Effects Showcase](https://tobitege.github.io/Flowery.NET/images/effects_showcase.webp)

### Fixed

- **DaisySelect**: Fixed dropdown popup positioning in Browser/WebAssembly when `SelectedIndex` is set during initialization
- **DaisyTextArea**: Fixed Filled variant bottom border styling to match other variants
- **Gallery**: Improved sidebar navigation performance by caching category views and speeding up section scrolling (notably in Browser/WebAssembly)
- **run_browser.ps1**: fixed to run with debug configuration by default

## [1.4.1] - 2025-12-13

### Added

- **Multi-platform Gallery**: New cross-platform architecture for the demo app (thanks @frandelfo !)
  - `Flowery.NET.Gallery` - Shared library with all UI and examples
  - `Flowery.NET.Gallery.Desktop` - Desktop host (Windows, Linux, macOS)
  - `Flowery.NET.Gallery.Browser` - WebAssembly host for browsers
  - `Flowery.NET.Gallery.Android` - Android mobile app
  - `Flowery.NET.Gallery.iOS` - iOS mobile app
- Build scripts: `scripts/build_all.ps1` with per-project build and timing summary
  - Run a full build with: `pwsh .\scripts\build_all.ps1`
- Build scripts: `scripts/run_browser.ps1` for WASM development
- Documentation: Gallery App Architecture section in README
- Gallery: Enhanced Carousel example with descriptive text and emoji icons per slide
- **Cross-platform state storage**: Sidebar state (last viewed item, collapsed categories) now persists in Browser/WASM
  - `IStateStorage` abstraction with platform-specific implementations
  - `FileStateStorage` for Desktop (uses `%LocalAppData%`)
  - `BrowserStateStorage` for WASM (uses browser `localStorage` via JS interop)
  - `StateStorageProvider` for runtime configuration

### Fixed

- **DaisyStack/DaisyCarousel**: Fixed navigation animations not working in Browser/WebAssembly
  - Root cause: Avalonia's `Animation.RunAsync()` with `TranslateTransform` properties doesn't work reliably across platforms
  - Solution: Replaced with manual property interpolation using easing functions for consistent behavior on Desktop, Browser, Android, and iOS
- Browser: Add `WasmBuildNative=true` (required for SkiaSharp in WASM)
- Browser: Add MutationObserver splash screen hide and error handling to `main.js`
- Android: Add `AcceptAndroidSDKLicenses=true` (avoids interactive license prompts)
- Desktop/Android: Add `WithInterFont()` for consistent font rendering across all platforms
- Shared library: Remove `Avalonia.Desktop` package (now in Desktop project only)
- Shared library: Delete `Program.cs` (entry point now in platform-specific hosts)

## [1.4.0] - 2025-12-12

### Added

- DaisyTabs: Per-tab color support:
  - Theme-independent end-user palette via `TabPaletteColor` (fixed colors)
  - Theme-aware semantic colors via `TabColor` (`DaisyColor`)
- DaisyTabs: Optional tab header context menu (EnableTabContextMenu) with:
  - Close Tab / Close Other Tabs / Close Tabs to the Right
  - Inline two-row color-dot picker (palette) with reset (hollow dot)
- DaisyTabs: Localized context menu strings for all supported languages
- Gallery: real-life new DaisyTabs example looking like a VS Code editor with colored tabs
- Gallery: Language selector dropdown in the sidebar (Home) for all supported languages, with persisted selection across sessions
- Localization: Python tooling to validate/sync RESX keys (`Utils/check_resx_keys.py`, `Utils/sync_resx_keys.py`)

### Changed

- Localization: `FloweryLocalization` now releases resources on culture switch and theme display names fall back to invariant resources / theme name when missing
- CI/Release: Localization RESX key validation is now enforced in GitHub workflows (missing keys fail the pipeline)

### Fixed

- Gallery Sidebar: Multi-template item rendering now uses `ItemsControl.DataTemplates` (fixes AVLN3000 in `FloweryComponentSidebar.axaml`)

## [1.3.1] - 2025-12-11

### Added

- Localization: Added Italian translations (`it`) - thanks @frandelfo!

## [1.3.0] - 2025-12-11

### Added

- **DaisyDateTimeline**: New horizontal scrollable date picker inspired by Flutter's easy_date_timeline
  - 5 size variants, 3 header types (None, MonthYear, Switcher), 6 disable strategies
  - Marked dates with secondary color highlighting and tooltips
  - Full keyboard navigation (arrow keys, Home/End, Page Up/Down, Enter to confirm)
  - Mouse wheel scrolling and click-drag panning
  - AutoWidth mode to fit exact number of visible days
  - Vertical and Horizontal layout modes
- **DaisyDateTimelineItem**: Individual date cell control with selection, today highlight, and marker states
- Gallery: New "Date Display" section with DateTimeline and Timeline examples
- DaisyIcons: Added DaisyIconDateDisplay (calendar icon)

![DaisyDateTimeline Examples](https://tobitege.github.io/Flowery.NET/images/DaisyDateTimeline.png)

### Changed

- Gallery: Moved Timeline examples from "Data Display" to new "Date Display" section
- Docs: External links now open in new browser tab (target="_blank")
- Docs: DaisyDateTimeline* controls marked as custom (✦ badge in sidebar)

## [1.2.0] - 2025-12-10

### Added

- DaisyTokens.axaml: Centralized design tokens for consistent sizing across controls (heights, fonts, padding, corner radii)
- DesignTokens.md: Documentation for design token system in llms-static/
- DaisyTabs: TabWidthMode property with Auto/Equal/Fixed modes to prevent layout shift
- DecimalExtensions: Static conversion methods for Hex/Binary/Octal/ColorHex/IP (for ViewModel use without control instance)
- Semantic content color resources (DaisyPrimaryContentBrush, DaisySecondaryContentBrush, etc.)

### Changed

- DaisyButton, DaisyInput, DaisySelect, DaisyNumericUpDown, DaisyTabs, DaisyBadge, DaisyFileInput: Refactored to use DynamicResource tokens
- Single-line controls now use fixed Height instead of MinHeight for accurate Size variant rendering

### Fixed

- DaisyButton/DaisyInput/DaisySelect/DaisyNumericUpDown/DaisyKbd/DaisyPagination: Size variants now display correct heights (MinHeight in nested Avalonia style selectors wasn't overriding base values)
- DaisyTabs: Fixed layout shift in Boxed and Lifted variants caused by FontWeight changes on selection
- DaisyInput: Watermark now respects VerticalContentAlignment property
- DaisyToolTip: Use semantic content brushes for variant foreground colors
- DaisyBadge/DaisyButton: Fixed foreground color handling with semantic content resources

## [1.1.0] - 2025-12-09

### Added

- DaisyThemeManager: `SuppressThemeApplication` property to prevent theme controls from overriding persisted themes during app initialization

### Fixed

- DaisyThemeDropdown: Constructor no longer overrides app's persisted theme preference. Dropdowns now sync to `CurrentThemeName` instead of applying "Dark" during construction.

## [1.0.9] - 2025-12-09

### Added

- DaisyThemeManager: `CustomThemeApplicator` hook allows apps to override default theme application behavior (e.g., in-place ThemeDictionary updates, persistence)
- DaisyThemeManager: `SetCurrentTheme()` helper method for custom applicators to update internal state
- Flowery.Capture.NET: New screen capture library for automated documentation screenshots (no NuGet yet)

### Changed

- Gallery: Auto-screen-grabbing of sections for docs
- Documentation: Enhanced generation with 90+ images
- Sidebar: Sorting improvements and reduced gaps

### Fixed

- ColorPickerDialog image display

## [1.0.8] - 2025-12-08

### Added

- DaisyNumericUpDown: Full-featured numeric input control with:
  - Multiple number bases: Decimal, Hexadecimal (0xFF), Binary (0b1010), Octal (0o755), ColorHex (#FF5733), IPAddress (192.168.1.1)
  - Prefix/Suffix support for currency and units
  - Thousand separators with locale-aware formatting
  - Optional clear button (appears on focus, resets to 0)
  - Per-octet increment/decrement for IP addresses with wrapping behavior
  - Real-time input filtering and paste validation
  - Helper methods: ToHexString(), ToBinaryString(), ToOctalString(), ToColorHexString(), ToIPAddressString()

![NumericUpDown Examples](https://tobitege.github.io/Flowery.NET/NumericUpDown_Examples.png)

## [1.0.7] - 2025-12-07

### Changed

- DaisyInput: Refactored template to separate background Border from content (matching DaisyButton pattern). This prevents opacity issues where styling the border would unintentionally affect text visibility (dimmed text in unfocused state).

## [1.0.6] - 2025-12-06

### Added

- ColorPicker controls (HslColor, color wheel, spectrum)
- DaisyStack: navigation and counter display with actual item stacking
- DaisyStatusIndicator: expanded to 27 animation variants
- Shared DaisyColor/DaisySize enums for consistency
- Accessibility features for select controls

### Changed

- Documentation site: enhanced navigation and responsive sidebar
- Stack demo with new assets

### Fixed

- Docs fixes for theme switcher and llms.txt generation

## [1.0.5] - 2025-12-04

### Fixed

- Release workflow ordering (parallel NuGet + Gallery, then Release)
- Duplicate file upload in release workflow

## [1.0.3] - 2025-12-04

### Added

- Documentation generator and GitHub Pages site
- DaisyLoading: 16+ new variants (MatrixRain, Hourglass, and more)
- DaisyLoading: basic accessibility support
- DaisyDock control with click handler examples
- DaisyStatus indicator control
- DaisyAvatarGroup control
- DaisyList control with examples
- Rating with half-star support

### Changed

- DaisyLoading refactored into separate files for maintainability
- DaisySteps with more options and examples
- DaisyPagination revised with more examples
- DaisyNavbar and DaisyMenu with more examples
- DaisyBreadcrumb revised with more examples
- DaisyCheckbox enhanced with more examples
- DaisySkeleton updated with examples
- DaisyTable revised with more examples
- DaisyStat improved
- Sidebar remembers open sections
- Sidebar now lists Custom Controls

### Fixed

- Glass rendering improvements
- Sidebar navigation and scroll targeting
- MainWindow DemoModal references
- GitHub workflow permissions for creating releases

## [1.0.2] - 2025-12-02

### Added

- DaisyGlass: real backdrop blur with multiple modes
- Gallery workflow automation
- Updated screenshot

## [1.0.1] - 2025-12-02

### Added

- Initial public release
- 35 DaisyUI themes (21 light, 14 dark)
- Core controls: Button, Input, Checkbox, Radio, Toggle, Select, TextArea, Range, Rating
- Layout controls: Card, Divider, Drawer, Hero, Join, Stack
- Navigation: Breadcrumbs, Menu, Navbar, Pagination, Steps, Tabs
- Feedback: Alert, Loading, Progress, RadialProgress, Skeleton, Toast
- Data Display: Accordion, Avatar, Badge, Carousel, ChatBubble, Collapse, Countdown, Diff, Kbd, Stat, Table, Timeline
- Theme controls: ThemeSwap, ThemeDropdown, ThemeRadio, ThemeController, ThemeManager
- Custom controls: ComponentSidebar, ModifierKeys
- Gallery demo application

[3.3.0]: https://github.com/tobitege/Flowery.NET/compare/v3.2.3...HEAD
[3.2.3]: https://github.com/tobitege/Flowery.NET/compare/v3.2.2...v3.2.3
[3.2.2]: https://github.com/tobitege/Flowery.NET/compare/v3.2.1...v3.2.2
[3.2.1]: https://github.com/tobitege/Flowery.NET/compare/v3.2.0...v3.2.1
[3.2.0]: https://github.com/tobitege/Flowery.NET/compare/v3.1.1...v3.2.0
[3.1.1]: https://github.com/tobitege/Flowery.NET/compare/v3.1.0...v3.1.1
[3.1.0]: https://github.com/tobitege/Flowery.NET/compare/v3.0.0...v3.1.0
[3.0.0]: https://github.com/tobitege/Flowery.NET/compare/v2.3.2...v3.0.0
[2.3.2]: https://github.com/tobitege/Flowery.NET/compare/v2.3.1...v2.3.2
[2.3.1]: https://github.com/tobitege/Flowery.NET/compare/v2.3.0...v2.3.1
[2.3.0]: https://github.com/tobitege/Flowery.NET/compare/v2.2.0...v2.3.0
[2.2.0]: https://github.com/tobitege/Flowery.NET/compare/v2.1.0...v2.2.0
[2.1.0]: https://github.com/tobitege/Flowery.NET/compare/v2.0.8...v2.1.0
[2.0.8]: https://github.com/tobitege/Flowery.NET/compare/v2.0.7...v2.0.8
[1.5.0]: https://github.com/tobitege/Flowery.NET/compare/v1.4.1...HEAD
[1.4.1]: https://github.com/tobitege/Flowery.NET/compare/v1.4.0...v1.4.1
[1.4.0]: https://github.com/tobitege/Flowery.NET/compare/v1.3.1...v1.4.0
[1.3.1]: https://github.com/tobitege/Flowery.NET/compare/v1.3.0...v1.3.1
[1.3.0]: https://github.com/tobitege/Flowery.NET/compare/v1.2.0...v1.3.0
[1.2.0]: https://github.com/tobitege/Flowery.NET/compare/v1.1.0...v1.2.0
[1.1.0]: https://github.com/tobitege/Flowery.NET/compare/v1.0.9...v1.1.0
[1.0.9]: https://github.com/tobitege/Flowery.NET/compare/v1.0.8...v1.0.9
[1.0.8]: https://github.com/tobitege/Flowery.NET/compare/v1.0.7...v1.0.8
[1.0.7]: https://github.com/tobitege/Flowery.NET/compare/v1.0.6...v1.0.7
[1.0.6]: https://github.com/tobitege/Flowery.NET/compare/v1.0.5...v1.0.6
[1.0.5]: https://github.com/tobitege/Flowery.NET/compare/v1.0.3...v1.0.5
[1.0.3]: https://github.com/tobitege/Flowery.NET/compare/v1.0.2...v1.0.3
[1.0.2]: https://github.com/tobitege/Flowery.NET/compare/v1.0.1...v1.0.2
[1.0.1]: https://github.com/tobitege/Flowery.NET/releases/tag/v1.0.1
[1.9.2]: https://github.com/tobitege/Flowery.NET/compare/v1.9.1...HEAD
[1.9.1]: https://github.com/tobitege/Flowery.NET/compare/v1.9.0...v1.9.1
[1.9.0]: https://github.com/tobitege/Flowery.NET/compare/v1.8.0...v1.9.0
