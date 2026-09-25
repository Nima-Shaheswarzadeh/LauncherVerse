using System;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media.Imaging;
using System.IO;
using System.Runtime.InteropServices.WindowsRuntime;

namespace LauncherVerse.Converters
{
    public class Base64ToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is string base64 && !string.IsNullOrEmpty(base64))
            {
                try
                {
                    var bytes = System.Convert.FromBase64String(base64);
                    using var managedStream = new MemoryStream(bytes, writable: false);
                    using var stream = managedStream.AsRandomAccessStream();
                    var image = new BitmapImage();
                    image.SetSource(stream);
                    return image;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Base64ToImageConverter error: " + ex.Message);
                    return null!;
                }
            }
            return null!;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }
}
