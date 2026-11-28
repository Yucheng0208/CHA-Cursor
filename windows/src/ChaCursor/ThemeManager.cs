using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using ChaCursor.Core;
using Microsoft.Win32;

namespace ChaCursor;

/// <summary>
/// Switches between the light and dark colour dictionaries. In "system" mode it follows
/// Settings › Personalisation › Colours › "Choose your app mode" and updates live when it changes.
/// </summary>
public static class ThemeManager
{
    public const string System = "system", Light = "light", Dark = "dark";
    public static readonly string[] Modes = [System, Light, Dark];

    public static string Mode { get; private set; } = System;
    public static bool IsDark { get; private set; }

    static bool _listening;

    /// <summary>The user's accent colour; null keeps the palette's own.</summary>
    public static Rgb? AccentColor { get; private set; }
    /// <summary>The app icon, drawn with the user's plate colour.</summary>
    public static ImageSource? Icon { get; private set; }

    public static void SetAccent(Rgb? color)
    {
        AccentColor = color;
        if (Application.Current.Resources.MergedDictionaries is { Count: > 0 } d) ApplyAccent(d[0]);
    }

    public static void SetIcon(Rgb plate)
    {
        Icon = AppIcon.Render(plate, 256);
        foreach (Window w in Application.Current.Windows) w.Icon = Icon;
    }

    /// <summary>Overrides the theme's accent brushes with ones derived from the picked colour.</summary>
    static void ApplyAccent(ResourceDictionary theme)
    {
        if (AccentColor is not { } picked) return;
        var a = Palette.Derive(picked, IsDark);
        static SolidColorBrush Brush(Rgb c, byte alpha = 255)
        {
            var b = new SolidColorBrush(Color.FromArgb(alpha, c.R, c.G, c.B));
            b.Freeze();
            return b;
        }
        theme["Accent"] = Brush(a.Main);
        theme["AccentHover"] = Brush(a.Main, 0xD9);
        theme["AccentPressed"] = Brush(a.Pressed);
        theme["OnAccent"] = Brush(a.OnMain);
        theme["AccentSoft"] = Brush(a.Soft);
        theme["Hover"] = Brush(a.Soft);
        theme["Pressed"] = Brush(a.SoftPressed);
        theme["Selected"] = Brush(a.Soft, 0xA6);
        theme["Custard"] = Brush(a.Main, 0xB3);
    }

    public static void Apply(string mode)
    {
        Mode = Modes.Contains(mode) ? mode : System;
        IsDark = Mode == Dark || (Mode == System && SystemUsesDarkMode());

        var dictionaries = Application.Current.Resources.MergedDictionaries;
        var theme = new ResourceDictionary { Source = new Uri($"pack://application:,,,/CHA-Cursor;component/Themes/{(IsDark ? "Dark" : "Light")}.xaml") };
        ApplyAccent(theme);
        if (dictionaries.Count > 0) dictionaries[0] = theme; else dictionaries.Add(theme);

        foreach (Window w in Application.Current.Windows) ApplyTitleBar(w);

        if (!_listening)
        {
            _listening = true;
            SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
        }
    }

    static void OnUserPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
    {
        if (Mode == System && e.Category is UserPreferenceCategory.General or UserPreferenceCategory.Color)
            Application.Current?.Dispatcher.BeginInvoke(() => Apply(System));
    }

    /// <summary>Stops following the system theme. SystemEvents asks for its handlers to be removed before exit.</summary>
    public static void StopListening()
    {
        if (!_listening) return;
        _listening = false;
        SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
    }

    /// <summary>
    /// Puts the chosen language's CJK font right after Segoe UI. WPF takes each character from the
    /// first font in the list that has it, so with a fixed list Japanese and Korean text would be drawn
    /// with the Chinese font (wrong kanji shapes, oddly spaced kana).
    /// </summary>
    public static void ApplyFont(string languageCode)
    {
        string[] cjk = languageCode switch
        {
            "ja" => ["Yu Gothic UI", "Meiryo UI", "Microsoft JhengHei UI", "Microsoft YaHei UI", "Malgun Gothic"],
            "ko" => ["Malgun Gothic", "Microsoft JhengHei UI", "Microsoft YaHei UI", "Yu Gothic UI"],
            "zh-Hans" => ["Microsoft YaHei UI", "Microsoft JhengHei UI", "Yu Gothic UI", "Malgun Gothic"],
            _ => ["Microsoft JhengHei UI", "Microsoft YaHei UI", "Yu Gothic UI", "Malgun Gothic"],
        };
        Application.Current.Resources["UiFont"] =
            new System.Windows.Media.FontFamily(string.Join(", ", new[] { "Segoe UI Variable Text", "Segoe UI" }.Concat(cjk)));
    }

    static bool SystemUsesDarkMode()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        return key?.GetValue("AppsUseLightTheme") is int v && v == 0;
    }

    /// <summary>Gives the window a dark or light title bar to match (Windows 10 20H1 and later).</summary>
    public static void ApplyTitleBar(Window window)
    {
        if (Icon is not null) window.Icon = Icon;
        var hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd == IntPtr.Zero) return;
        int dark = IsDark ? 1 : 0;
        if (DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int)) != 0)
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE_OLD, ref dark, sizeof(int));
    }

    const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    const int DWMWA_USE_IMMERSIVE_DARK_MODE_OLD = 19;

    [DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
