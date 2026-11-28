using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ChaCursor.Core;

namespace ChaCursor;

/// <summary>
/// Draws the app icon: the Purin face on a rounded plate of the user's colour, laid out like
/// tools/update-icons.sh (and the Mac icon) so the running app matches the installed one.
/// </summary>
public static class AppIcon
{
    static readonly BitmapImage Face = Load();

    static BitmapImage Load()
    {
        var image = new BitmapImage(new Uri("pack://application:,,,/CHA-Cursor;component/Assets/Logo.png"));
        image.Freeze();
        return image;
    }

    public static BitmapSource Render(Rgb plate, int size)
    {
        double side = size * 824.0 / 1024, inset = (size - side) / 2, radius = side * 0.225;
        double ratio = Math.Min(side * 0.78 / Face.PixelWidth, side * 0.78 / Face.PixelHeight);
        double w = Face.PixelWidth * ratio, h = Face.PixelHeight * ratio;
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromRgb(plate.R, plate.G, plate.B)), null, new Rect(inset, inset, side, side), radius, radius);
            dc.DrawImage(Face, new Rect((size - w) / 2, (size - h) / 2, w, h));
        }
        RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
        var bitmap = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        return bitmap;
    }
}
