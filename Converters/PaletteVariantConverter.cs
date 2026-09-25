using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;
using Windows.Foundation;
using Windows.UI;

namespace LauncherVerse.Converters
{
    public sealed class PaletteVariantConverter : IValueConverter
    {
        private static readonly (string Start, string Middle, string End)[] Palettes =
        [
            ("#4C1D95", "#7C3AED", "#DB2777"),
            ("#0F766E", "#0891B2", "#2563EB"),
            ("#9A3412", "#EA580C", "#F59E0B"),
            ("#166534", "#16A34A", "#84CC16"),
            ("#9F1239", "#E11D48", "#7C3AED"),
            ("#1E3A8A", "#2563EB", "#06B6D4")
        ];

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            int variant = value is int number ? Math.Abs(number) % Palettes.Length : 0;
            string mode = parameter?.ToString() ?? "Background";
            (string start, string middle, string end) = Palettes[variant];

            return mode switch
            {
                "Accent" => new SolidColorBrush(ParseColor(end)),
                "Secondary" => new SolidColorBrush(ParseColor(start)),
                "CircleSize" => 116d + (variant * 13),
                "CircleLeft" => -34d + (variant * 21),
                "CircleTop" => 18d + ((variant % 3) * 34),
                "StripeLeft" => -70d + (variant * 16),
                "StripeTop" => 62d + ((variant % 2) * 56),
                "StripeRotation" => -32d + (variant * 14),
                _ => CreateGradient(variant, start, middle, end)
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotSupportedException();

        private static Brush CreateGradient(int variant, string start, string middle, string end)
        {
            LinearGradientBrush brush = new()
            {
                StartPoint = variant % 2 == 0 ? new Point(0, 0) : new Point(1, 0),
                EndPoint = variant % 2 == 0 ? new Point(1, 1) : new Point(0, 1)
            };
            brush.GradientStops.Add(new GradientStop { Color = ParseColor(start), Offset = 0 });
            brush.GradientStops.Add(new GradientStop { Color = ParseColor(middle), Offset = 0.52 });
            brush.GradientStops.Add(new GradientStop { Color = ParseColor(end), Offset = 1 });
            return brush;
        }

        private static Color ParseColor(string value)
        {
            string hex = value.TrimStart('#');
            return Color.FromArgb(
                255,
                System.Convert.ToByte(hex.Substring(0, 2), 16),
                System.Convert.ToByte(hex.Substring(2, 2), 16),
                System.Convert.ToByte(hex.Substring(4, 2), 16));
        }
    }
}
