using System.Globalization;

namespace ChaCursor.Core;

/// <summary>An sRGB colour, 0–255 per channel.</summary>
public readonly record struct Rgb(byte R, byte G, byte B)
{
    public string Hex => $"#{R:X2}{G:X2}{B:X2}";

    public static Rgb? Parse(string? text)
    {
        var s = (text ?? "").Trim().TrimStart('#');
        if (s.Length == 3) s = string.Concat(s.Select(c => $"{c}{c}"));
        if (s.Length != 6 || !int.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var v)) return null;
        return new Rgb((byte)(v >> 16), (byte)(v >> 8), (byte)v);
    }

    /// <summary>WCAG relative luminance.</summary>
    public double Luminance
    {
        get
        {
            static double Lin(byte c) { double x = c / 255.0; return x <= 0.04045 ? x / 12.92 : Math.Pow((x + 0.055) / 1.055, 2.4); }
            return 0.2126 * Lin(R) + 0.7152 * Lin(G) + 0.0722 * Lin(B);
        }
    }

    public static double Contrast(Rgb a, Rgb b)
    {
        double x = a.Luminance, y = b.Luminance;
        return (Math.Max(x, y) + 0.05) / (Math.Min(x, y) + 0.05);
    }

    public (double H, double S, double L) ToHsl()
    {
        double r = R / 255.0, g = G / 255.0, b = B / 255.0;
        double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b)), l = (max + min) / 2, d = max - min;
        if (d < 1e-9) return (0, 0, l);
        double s = d / (1 - Math.Abs(2 * l - 1));
        double h = max == r ? (g - b) / d % 6 : max == g ? (b - r) / d + 2 : (r - g) / d + 4;
        return ((h * 60 + 360) % 360, s, l);
    }

    public static Rgb FromHsl(double h, double s, double l)
    {
        s = Math.Clamp(s, 0, 1); l = Math.Clamp(l, 0, 1);
        double c = (1 - Math.Abs(2 * l - 1)) * s, x = c * (1 - Math.Abs(h / 60 % 2 - 1)), m = l - c / 2;
        var (r, g, b) = h switch { < 60 => (c, x, 0.0), < 120 => (x, c, 0.0), < 180 => (0.0, c, x), < 240 => (0.0, x, c), < 300 => (x, 0.0, c), _ => (c, 0.0, x) };
        static byte B(double v) => (byte)Math.Round(Math.Clamp(v, 0, 1) * 255);
        return new Rgb(B(r + m), B(g + m), B(b + m));
    }
}

/// <summary>
/// The colours users can pick for the app icon's plate and for the accent colour, and how a full
/// light / dark accent palette is derived from one picked colour so text stays readable.
/// The Mac edition (macos/development/app/Studio.swift) uses the same presets and rules.
/// </summary>
public static class Palette
{
    public sealed record Preset(string Id, Rgb Color);

    public static readonly IReadOnlyList<Preset> Presets =
    [
        new("custard", new Rgb(0xFA, 0xD6, 0x6B)),
        new("honey", new Rgb(0xF7, 0xC8, 0x73)),
        new("apricot", new Rgb(0xF5, 0xB9, 0x7A)),
        new("caramel", new Rgb(0xE3, 0x9A, 0x55)),
        new("strawberry", new Rgb(0xF9, 0xC6, 0xC9)),
        new("cream", new Rgb(0xFC, 0xF8, 0xED)),
    ];

    /// <summary>The icon plate everyone starts with.</summary>
    public static readonly Rgb DefaultIcon = new(0xFC, 0xF8, 0xED);

    public sealed record Accent(Rgb Main, Rgb Pressed, Rgb OnMain, Rgb Soft, Rgb SoftPressed);

    static readonly Rgb White = new(255, 255, 255), DarkCanvas = new(0x2E, 0x21, 0x17), DarkText = new(0x3D, 0x26, 0x17);

    /// <summary>
    /// The accent palette for one picked colour. In light mode the colour is deepened until it reads
    /// as text on white (contrast 4.5:1); in dark mode it is brightened until it stands out on the
    /// chocolate background (contrast 7:1). The soft tones are pale (light) or deep (dark) versions
    /// used for hover and selection.
    /// </summary>
    public static Accent Derive(Rgb picked, bool dark)
    {
        var (h, s, l) = picked.ToHsl();
        if (dark)
        {
            double ld = l;
            var main = Rgb.FromHsl(h, s, ld);
            while (Rgb.Contrast(main, DarkCanvas) < 7 && ld < 0.95) main = Rgb.FromHsl(h, s, ld += 0.01);
            return new Accent(main, Rgb.FromHsl(h, s, Math.Max(0, ld - 0.10)), DarkText,
                              Rgb.FromHsl(h, s * 0.45, 0.30), Rgb.FromHsl(h, s * 0.45, 0.38));
        }
        else
        {
            double ll = l, sl = Math.Max(s, 0.45);
            var main = Rgb.FromHsl(h, sl, ll);
            while (Rgb.Contrast(main, White) < 4.5 && ll > 0.05) main = Rgb.FromHsl(h, sl, ll -= 0.01);
            return new Accent(main, Rgb.FromHsl(h, sl, Math.Max(0, ll - 0.07)), White,
                              Rgb.FromHsl(h, Math.Max(s, 0.6), 0.86), Rgb.FromHsl(h, Math.Max(s, 0.6), 0.70));
        }
    }
}
