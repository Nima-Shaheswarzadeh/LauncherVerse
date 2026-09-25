using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.Foundation;
using Windows.UI;

namespace LauncherVerse.Converters
{
    public sealed class AccentColorToGradientBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            Color accent = ParseColor(value as string ?? "#3A6EA5");
            LinearGradientBrush brush = new()
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1)
            };
            brush.GradientStops.Add(new GradientStop { Color = Adjust(accent, 0.48), Offset = 0 });
            brush.GradientStops.Add(new GradientStop { Color = accent, Offset = 0.55 });
            brush.GradientStops.Add(new GradientStop { Color = Adjust(accent, 1.35), Offset = 1 });
            return brush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotSupportedException();

        private static Color Adjust(Color color, double factor)
            => Color.FromArgb(
                color.A,
                (byte)Math.Clamp(color.R * factor, 0, 255),
                (byte)Math.Clamp(color.G * factor, 0, 255),
                (byte)Math.Clamp(color.B * factor, 0, 255));

        private static Color ParseColor(string value)
        {
            try
            {
                string hex = value.TrimStart('#');
                return Color.FromArgb(
                    255,
                    System.Convert.ToByte(hex.Substring(0, 2), 16),
                    System.Convert.ToByte(hex.Substring(2, 2), 16),
                    System.Convert.ToByte(hex.Substring(4, 2), 16));
            }
            catch
            {
                return Color.FromArgb(255, 58, 110, 165);
            }
        }
    }
}
