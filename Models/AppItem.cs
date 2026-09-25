using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using LauncherVerse.Services;

namespace LauncherVerse.Models
{
    public class AppItem : INotifyPropertyChanged
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string ExecutablePath { get; set; } = string.Empty;
        public string Category { get; set; } = "برنامه‌ها";
        public string BadgeText { get; set; } = string.Empty;
        public int PaletteVariant { get; set; }
        public string IconGlyph { get; set; } = "\uE756";
        public string IconPngBase64 { get; set; } = string.Empty;
        public string AccentColorHex { get; set; } = "#3A6EA5";
        public long InstallSizeBytes { get; set; }
        public string Platform { get; set; } = "Windows";

        public string CategoryText => AppSettingsService.Instance.Current.Language == "English"
            ? Category switch
            {
                "برنامه‌ها" => "Apps",
                "بازی‌ها" => "Games",
                "سرگرمی" => "Entertainment",
                "ابزارها" => "Tools",
                _ => Category
            }
            : Category;

        public string InstallSizeText => InstallSizeBytes switch
        {
            >= 1_073_741_824 => $"{InstallSizeBytes / 1_073_741_824d:0.0} GB",
            >= 1_048_576 => $"{InstallSizeBytes / 1_048_576d:0.0} MB",
            >= 1024 => $"{InstallSizeBytes / 1024d:0.0} KB",
            > 0 => $"{InstallSizeBytes} B",
            _ => AppSettingsService.Instance.Current.Language == "English" ? "Unknown" : "نامشخص"
        };

        private bool _isPinned;
        public bool IsPinned
        {
            get => _isPinned;
            set { if (_isPinned != value) { _isPinned = value; OnPropertyChanged(); } }
        }

        private DateTimeOffset? _lastRunAt;
        public DateTimeOffset? LastRunAt
        {
            get => _lastRunAt;
            set { _lastRunAt = value; OnPropertyChanged(); OnPropertyChanged(nameof(LastRunText)); }
        }

        private TimeSpan _totalPlayTime = TimeSpan.Zero;
        public TimeSpan TotalPlayTime
        {
            get => _totalPlayTime;
            set { _totalPlayTime = value; OnPropertyChanged(); OnPropertyChanged(nameof(PlayTimeText)); }
        }

        public string LastRunText => LastRunAt is null
            ? (AppSettingsService.Instance.Current.Language == "English" ? "Never launched" : "هنوز اجرا نشده")
            : FormatRelative(LastRunAt.Value);

        public string PlayTimeText
        {
            get
            {
                bool english = AppSettingsService.Instance.Current.Language == "English";
                if (TotalPlayTime.TotalMinutes < 1) return english ? "Less than a minute" : "کمتر از یک دقیقه";
                if (TotalPlayTime.TotalHours >= 1)
                    return english
                        ? $"{(int)TotalPlayTime.TotalHours} h {TotalPlayTime.Minutes} min"
                        : $"{(int)TotalPlayTime.TotalHours} ساعت و {TotalPlayTime.Minutes} دقیقه";
                return english ? $"{(int)TotalPlayTime.TotalMinutes} min" : $"{(int)TotalPlayTime.TotalMinutes} دقیقه";
            }
        }

        private static string FormatRelative(DateTimeOffset time)
        {
            var span = DateTimeOffset.Now - time;
            bool english = AppSettingsService.Instance.Current.Language == "English";
            if (span.TotalMinutes < 1) return english ? "Just now" : "همین الان";
            if (span.TotalMinutes < 60) return english ? $"{(int)span.TotalMinutes} min ago" : $"{(int)span.TotalMinutes} دقیقه پیش";
            if (span.TotalHours < 24) return english ? $"{(int)span.TotalHours} h ago" : $"{(int)span.TotalHours} ساعت پیش";
            return english ? $"{(int)span.TotalDays} d ago" : $"{(int)span.TotalDays} روز پیش";
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
