using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using ChaCursor.Core;

namespace ChaCursor;

/// <summary>
/// The screenshot mode (<c>--screenshots &lt;folder&gt;</c>): fills a demo theme with the Purin face, then
/// for every language captures the main window, dark mode, More pointers, the magic wand, calibration,
/// the timeline and the four Settings tabs as PNG files laid out like <c>windows/docs/images</c>.
/// Everything happens in a temporary data folder and nothing is applied to Windows.
/// </summary>
public partial class MainWindow
{
    /// <summary>Set by <see cref="App"/> when started with <c>--screenshots</c>.</summary>
    public static string? ScreenshotFolder;

    static readonly (string Code, string Folder, string Theme)[] TourLanguages =
    [
        ("zh-Hant", "tw", "布丁主題"), ("zh-Hans", "zh-Hans", "布丁主题"), ("en", "en", "Purin"), ("ja", "ja", "プリン"), ("ko", "ko", "푸딩"),
    ];

    async Task RunScreenshotTour(string output)
    {
        try
        {
            Splash.Visibility = Visibility.Collapsed;
            Topmost = true;
            WindowState = WindowState.Normal;
            Width = Math.Min(1280, SystemParameters.WorkArea.Width - 16);
            Height = Math.Min(860, SystemParameters.WorkArea.Height - 16);
            Left = SystemParameters.WorkArea.Left + 8;
            Top = SystemParameters.WorkArea.Top + 8;

            // Demo images: the Purin face, and a little bouncing animation of it for Wait and the timeline.
            var images = Path.Combine(CursorSystem.DataDir, "demo-images");
            Directory.CreateDirectory(images);
            var face = Path.Combine(images, "purin.png");
            SavePng(DemoFrame(0, 0), face);
            var frames = new List<string>();
            double[] angles = [-10, -5, 0, 5, 10, 5], lifts = [0, 6, 10, 6, 0, -3];
            for (int i = 0; i < angles.Length; i++)
            {
                var path = Path.Combine(images, $"{i + 1}.png");
                SavePng(DemoFrame(angles[i], lifts[i]), path);
                frames.Add(path);
            }

            foreach (var mode in CursorModes.Main)
            {
                _studio.SetMode(mode);
                _studio.ImportFrames(mode == CursorModes.Wait ? frames : [face]);
                await Idle();
            }
            _studio.SetMode(CursorModes.Arrow);

            foreach (var (code, folder, theme) in TourLanguages)
            {
                var dir = Path.Combine(output, folder);
                Directory.CreateDirectory(dir);
                _studio.SetLanguage(code);
                _studio.Rename(theme);
                _studio.SetAppearance("light");
                await Settle();
                Capture(this, Path.Combine(dir, "main.png"));

                _studio.SetAppearance("dark");
                await Settle();
                Capture(this, Path.Combine(dir, "main-dark.png"));
                _studio.SetAppearance("light");
                await Settle();

                OnMoreClicked(MoreButton, new RoutedEventArgs());
                await Settle();
                Capture(this, Path.Combine(dir, "more-pointers.png"));
                MoreMenu.IsOpen = false;
                Refresh();
                await Settle();

                _studio.WandActive = true;
                Refresh();
                await Settle();
                Capture(this, Path.Combine(dir, "magic-wand.png"));
                _studio.WandActive = false;
                Refresh();
                await Settle();

                if (_studio.Preview(_studio.Slot) is { } preview)
                {
                    var calibration = new CalibrationWindow(_studio.Slot, preview.Cursor, _studio.HotspotOf(_studio.Slot), _studio.BaseSize) { Owner = this, Topmost = true };
                    await ShowAndCapture(calibration, Path.Combine(dir, "calibrate.png"));
                }
                await ShowAndCapture(new TimelineWindow(_studio, frames) { Owner = this, Topmost = true }, Path.Combine(dir, "timeline.png"));

                foreach (var (tab, name) in new[] { (SettingsWindow.General, "settings"), (SettingsWindow.Colors, "colors"), (SettingsWindow.About, "about"), (SettingsWindow.Report, "report") })
                    await ShowAndCapture(new SettingsWindow(_studio, this, tab) { Owner = this, Topmost = true }, Path.Combine(dir, name + ".png"));
            }
        }
        catch (Exception e)
        {
            File.WriteAllText(Path.Combine(output, "screenshot-error.txt"), e.ToString());
        }
        finally
        {
            try { Directory.Delete(CursorSystem.DataDir, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            Close();
        }
    }

    async Task Idle()
    {
        for (int i = 0; i < 200 && _studio.Busy; i++) await Task.Delay(50);
        await Settle();
    }

    async Task Settle()
    {
        await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
        await Task.Delay(450);
        await Dispatcher.InvokeAsync(() => { }, DispatcherPriority.ApplicationIdle);
    }

    async Task ShowAndCapture(Window window, string path)
    {
        window.Show();
        await Settle();
        Capture(window, path);
        window.Close();
        await Settle();
    }

    /// <summary>The Purin face, tilted and lifted for an animation frame, on a transparent 256 px canvas.</summary>
    static BitmapSource DemoFrame(double angle, double lift)
    {
        var face = new BitmapImage(new Uri("pack://application:,,,/CHA-Cursor;component/Assets/Logo.png"));
        const int size = 256;
        double w = size * 0.86, h = w * face.PixelHeight / face.PixelWidth;
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.PushTransform(new RotateTransform(angle, size / 2.0, size / 2.0));
            dc.DrawImage(face, new Rect((size - w) / 2, (size - h) / 2 - lift, w, h));
            dc.Pop();
        }
        var bitmap = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        return bitmap;
    }

    static void SavePng(BitmapSource image, string path)
    {
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(image));
        using var file = File.Create(path);
        encoder.Save(file);
    }

    /// <summary>Copies the window's area of the screen (title bar, shadows excluded, open menus included).</summary>
    static void Capture(Window window, string path)
    {
        var hwnd = new WindowInteropHelper(window).Handle;
        if (DwmGetWindowAttribute(hwnd, DWMWA_EXTENDED_FRAME_BOUNDS, out var r, Marshal.SizeOf<RECT>()) != 0) GetWindowRect(hwnd, out r);
        int w = r.Right - r.Left, h = r.Bottom - r.Top;
        var screen = GetDC(IntPtr.Zero);
        var memory = CreateCompatibleDC(screen);
        var bitmap = CreateCompatibleBitmap(screen, w, h);
        var old = SelectObject(memory, bitmap);
        try
        {
            BitBlt(memory, 0, 0, w, h, screen, r.Left, r.Top, SRCCOPY | CAPTUREBLT);
            SelectObject(memory, old);
            var source = Imaging.CreateBitmapSourceFromHBitmap(bitmap, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            SavePng(source, path);
        }
        finally
        {
            DeleteObject(bitmap);
            DeleteDC(memory);
            ReleaseDC(IntPtr.Zero, screen);
        }
    }

    const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
    const uint SRCCOPY = 0x00CC0020, CAPTUREBLT = 0x40000000;

    [StructLayout(LayoutKind.Sequential)]
    struct RECT { public int Left, Top, Right, Bottom; }

    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr hwnd, int attribute, out RECT value, int size);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hwnd, IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleBitmap(IntPtr dc, int width, int height);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr obj);
    [DllImport("gdi32.dll")] [return: MarshalAs(UnmanagedType.Bool)] static extern bool BitBlt(IntPtr dest, int x, int y, int w, int h, IntPtr src, int sx, int sy, uint rop);
    [DllImport("gdi32.dll")] [return: MarshalAs(UnmanagedType.Bool)] static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] [return: MarshalAs(UnmanagedType.Bool)] static extern bool DeleteDC(IntPtr dc);
}
