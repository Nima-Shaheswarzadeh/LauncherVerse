using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using LauncherVerse.Models;
using LauncherVerse.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Windows.Gaming.Input;

namespace LauncherVerse.Views
{
    public sealed partial class AndroidSpacePage : Page
    {
        private readonly AppLibraryService _library = AppLibraryService.Instance;
        private readonly DispatcherTimer _statusTimer = new() { Interval = TimeSpan.FromSeconds(2) };
        private string _selectedFilter = "همه";

        public ObservableCollection<AppItem> FilteredItems { get; } = new();

        public AndroidSpacePage()
        {
            InitializeComponent();
            _library.AndroidItems.CollectionChanged += Items_CollectionChanged;
            _statusTimer.Tick += StatusTimer_Tick;
            RefreshItems();
        }

        private void AndroidSpacePage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshItems(); UpdateStatus(); _statusTimer.Start();
        }

        private void AndroidSpacePage_Unloaded(object sender, RoutedEventArgs e)
        {
            _statusTimer.Stop();
            _library.AndroidItems.CollectionChanged -= Items_CollectionChanged;
        }

        private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) { RefreshItems(); UpdateStorage(); }
        private void StatusTimer_Tick(object? sender, object e) => UpdateStatus();

        private void SearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args) => RefreshItems();

        private void FilterChip_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not ToggleButton selected) return;
            foreach (ToggleButton chip in FilterChips.Children.OfType<ToggleButton>()) chip.IsChecked = ReferenceEquals(chip, selected);
            _selectedFilter = selected.Tag?.ToString() ?? "همه";
            RefreshItems();
        }

        private void RefreshItems()
        {
            string query = SearchBox?.Text?.Trim() ?? string.Empty;
            var source = _library.AndroidItems.AsEnumerable();
            source = _selectedFilter switch
            {
                "اخیر" => source.Where(x => x.LastRunAt.HasValue).OrderByDescending(x => x.LastRunAt),
                "همه" => source,
                _ => source.Where(x => x.Category == _selectedFilter)
            };
            if (!string.IsNullOrWhiteSpace(query)) source = source.Where(x => x.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase));
            FilteredItems.Clear(); foreach (AppItem item in source) FilteredItems.Add(item);
        }

        private void LaunchButton_Click(object sender, RoutedEventArgs e) { if (sender is FrameworkElement { DataContext: AppItem item }) _library.Launch(item); }
        private void LaunchAsAdministratorButton_Click(object sender, RoutedEventArgs e) { if (sender is FrameworkElement { DataContext: AppItem item }) _library.Launch(item, true); }
        private void TogglePinButton_Click(object sender, RoutedEventArgs e) { if (sender is FrameworkElement { DataContext: AppItem item }) _library.TogglePin(item); }

        private async void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { DataContext: AppItem item }) return;
            ContentDialog dialog = new() { Title = "حذف برنامه", Content = "برنامه از کتابخانه حذف شود؟", PrimaryButtonText = "تأیید", CloseButtonText = "انصراف", DefaultButton = ContentDialogButton.Close, XamlRoot = XamlRoot };
            if (AppSettingsService.Instance.Current.Language == "English")
            {
                dialog.Title = "Remove app";
                dialog.Content = "Remove this app from the Android library?";
                dialog.PrimaryButtonText = "Remove";
                dialog.CloseButtonText = "Cancel";
            }
            if (await dialog.ShowAsync() == ContentDialogResult.Primary) _library.Remove(item);
        }

        private void UpdateStatus()
        {
            var memory = new MemoryStatusEx();
            if (GlobalMemoryStatusEx(memory))
            {
                RamProgress.Value = memory.MemoryLoad;
                double used = (memory.TotalPhysical - memory.AvailablePhysical) / 1_073_741_824d;
                double total = memory.TotalPhysical / 1_073_741_824d;
                RamUsageText.Text = $"{used:0.0} GB / {total:0.0} GB — {memory.MemoryLoad}%";
            }

            bool androidRunning = Process.GetProcesses().Any(p => p.ProcessName.Contains("Wsa", StringComparison.OrdinalIgnoreCase));
            bool english = AppSettingsService.Instance.Current.Language == "English";
            AndroidStatusTitle.Text = english
                ? (androidRunning ? "Android status — ready" : "Android status — inactive")
                : (androidRunning ? "حالت Android — آماده به کار" : "حالت Android — غیرفعال");
            AndroidStatusSubtitle.Text = english
                ? (androidRunning ? "Android service is connected and ready" : "No WSA service is currently running")
                : (androidRunning ? "سرویس Android متصل و قابل استفاده است" : "سرویسی با نام WSA در حال اجرا نیست");

            var controller = RawGameController.RawGameControllers.FirstOrDefault();
            bool connected = controller is not null;
            ControllerNameText.Text = controller?.DisplayName ?? (english ? "No controller found" : "کنترلری پیدا نشد");
            ControllerStatusText.Text = connected ? "Connected" : "Disconnected";
            ControllerStatusDot.Fill = new SolidColorBrush(connected ? Microsoft.UI.Colors.SpringGreen : Microsoft.UI.Colors.Gray);
            UpdateStorage();
        }

        private async void QuickAction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { Tag: string key }) return;
            var settings = AppSettingsService.Instance.Current;
            string path = key switch
            {
                "AdbPath" => settings.AdbPath,
                "WsaPath" => settings.WsaPath,
                "ApkInstallerPath" => settings.ApkInstallerPath,
                "FileManagerPath" => settings.FileManagerPath,
                _ => string.Empty
            };

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                try
                {
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                    return;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Quick action error: " + ex.Message);
                }
            }

            bool english = settings.Language == "English";
            ContentDialog dialog = new()
            {
                Title = english ? "Tool path is not configured" : "مسیر ابزار تنظیم نشده",
                Content = english ? "Choose the app for this shortcut on the Settings page." : "از صفحهٔ تنظیمات، برنامهٔ مربوط به این میان‌بر را انتخاب کنید.",
                CloseButtonText = english ? "OK" : "باشه",
                XamlRoot = XamlRoot
            };
            await dialog.ShowAsync();
        }

        private void UpdateStorage()
        {
            long apps = _library.AndroidItems.Where(x => x.Category == "برنامه‌ها").Sum(x => x.InstallSizeBytes);
            long games = _library.AndroidItems.Where(x => x.Category == "بازی‌ها").Sum(x => x.InstallSizeBytes);
            long tools = _library.AndroidItems.Where(x => x.Category == "ابزارها").Sum(x => x.InstallSizeBytes);
            long total = _library.AndroidItems.Sum(x => x.InstallSizeBytes);
            long other = Math.Max(0, total - apps - games - tools);
            double divisor = Math.Max(1, total);
            AppsSizeColumn.Width = new GridLength(Math.Max(0.02, apps / divisor), GridUnitType.Star);
            GamesSizeColumn.Width = new GridLength(Math.Max(0.02, games / divisor), GridUnitType.Star);
            ToolsSizeColumn.Width = new GridLength(Math.Max(0.02, tools / divisor), GridUnitType.Star);
            OtherSizeColumn.Width = new GridLength(Math.Max(0.02, other / divisor), GridUnitType.Star);
            TotalSizeText.Text = FormatBytes(total);
            CategorySizesText.Text = AppSettingsService.Instance.Current.Language == "English"
                ? $"Apps {FormatBytes(apps)}   Games {FormatBytes(games)}   Tools {FormatBytes(tools)}   Other {FormatBytes(other)}"
                : $"برنامه‌ها {FormatBytes(apps)}   بازی‌ها {FormatBytes(games)}   ابزارها {FormatBytes(tools)}   سایر {FormatBytes(other)}";
        }

        private static string FormatBytes(long bytes) => bytes >= 1_073_741_824 ? $"{bytes / 1_073_741_824d:0.0} GB" : bytes >= 1_048_576 ? $"{bytes / 1_048_576d:0.0} MB" : bytes >= 1024 ? $"{bytes / 1024d:0.0} KB" : $"{bytes} B";

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private sealed class MemoryStatusEx
        {
            public uint Length = (uint)Marshal.SizeOf<MemoryStatusEx>(); public uint MemoryLoad;
            public ulong TotalPhysical; public ulong AvailablePhysical; public ulong TotalPageFile; public ulong AvailablePageFile;
            public ulong TotalVirtual; public ulong AvailableVirtual; public ulong AvailableExtendedVirtual;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MemoryStatusEx buffer);
    }
}
