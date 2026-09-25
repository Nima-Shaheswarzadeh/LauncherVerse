using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;

namespace LauncherVerse.Converters
{
    public sealed class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            bool hasValue = value is string text && !string.IsNullOrWhiteSpace(text);
            bool inverse = string.Equals(parameter?.ToString(), "Inverse", StringComparison.OrdinalIgnoreCase);
            return hasValue != inverse ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotSupportedException();
    }
}
