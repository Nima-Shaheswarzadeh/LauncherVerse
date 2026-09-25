using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;

namespace LauncherVerse.Services
{
    public static class IconHelper
    {
        private const uint ShgfiIcon = 0x000000100;
        private const uint ShgfiLargeIcon = 0x000000000;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct ShFileInfo
        {
            public IntPtr IconHandle;
            public int IconIndex;
            public uint Attributes;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string DisplayName;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string TypeName;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SHGetFileInfo(
            string path,
            uint fileAttributes,
            ref ShFileInfo fileInfo,
            uint fileInfoSize,
            uint flags);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool DestroyIcon(IntPtr iconHandle);

        public static (string base64Png, string accentHex) ExtractIconData(string path)
        {
            try
            {
                var info = new ShFileInfo();
                IntPtr result = SHGetFileInfo(
                    path,
                    0,
                    ref info,
                    (uint)Marshal.SizeOf<ShFileInfo>(),
                    ShgfiIcon | ShgfiLargeIcon);

                if (result == IntPtr.Zero || info.IconHandle == IntPtr.Zero)
                {
                    return ExtractAssociatedIcon(path);
                }

                using var shellIcon = Icon.FromHandle(info.IconHandle);
                using var icon = (Icon)shellIcon.Clone();
                DestroyIcon(info.IconHandle);

                using var bitmap = icon.ToBitmap();
                return EncodeBitmap(bitmap);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Icon extraction error: " + ex.Message);
                return (string.Empty, "#3A6EA5");
            }
        }

        public static (string base64Png, string accentHex) ExtractImageData(string path)
        {
            try
            {
                using var source = Image.FromFile(path);
                using var bitmap = new Bitmap(source);
                return EncodeBitmap(bitmap);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Custom icon error: " + ex.Message);
                return (string.Empty, "#3A6EA5");
            }
        }

        private static (string base64Png, string accentHex) ExtractAssociatedIcon(string path)
        {
            using var icon = Icon.ExtractAssociatedIcon(path);
            if (icon is null)
            {
                return (string.Empty, "#3A6EA5");
            }

            using var bitmap = icon.ToBitmap();
            return EncodeBitmap(bitmap);
        }

        private static (string base64Png, string accentHex) EncodeBitmap(Bitmap bitmap)
        {
            using var stream = new MemoryStream();
            bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            return (Convert.ToBase64String(stream.ToArray()), GetDominantColor(bitmap));
        }

        private static string GetDominantColor(Bitmap bitmap)
        {
            long r = 0, g = 0, b = 0, count = 0;
            var step = Math.Max(1, bitmap.Width / 16);
            for (int x = 0; x < bitmap.Width; x += step)
            {
                for (int y = 0; y < bitmap.Height; y += step)
                {
                    var pixel = bitmap.GetPixel(x, y);
                    if (pixel.A < 40) continue;
                    r += pixel.R; g += pixel.G; b += pixel.B; count++;
                }
            }
            if (count == 0) return "#3A6EA5";
            r /= count; g /= count; b /= count;
            r = Math.Min(255, r + 20); g = Math.Min(255, g + 20); b = Math.Min(255, b + 20);
            return $"#{r:X2}{g:X2}{b:X2}";
        }
    }
}
