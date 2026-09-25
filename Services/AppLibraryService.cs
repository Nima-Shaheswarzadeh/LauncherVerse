using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using LauncherVerse.Models;
using Microsoft.UI.Dispatching;

namespace LauncherVerse.Services
{
    public class AppLibraryService
    {
        private static readonly Lazy<AppLibraryService> _instance = new(() => new AppLibraryService());
        public static AppLibraryService Instance => _instance.Value;

        public ObservableCollection<AppItem> Items { get; } = new();
        public ObservableCollection<AppItem> AndroidItems { get; } = new();

        private readonly string _storagePath;
        private readonly string _androidStoragePath;
        private readonly DispatcherQueue? _dispatcherQueue;

        private AppLibraryService()
        {
            _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "LauncherVerse");
            Directory.CreateDirectory(folder);
            _storagePath = Path.Combine(folder, "library.json");
            _androidStoragePath = Path.Combine(folder, "android-library.json");
            Load(Items, _storagePath, "Windows");
            Load(AndroidItems, _androidStoragePath, "Android");
        }

        public AppItem AddFromPath(string path, string category = "برنامه‌ها", string? customIconPath = null)
        {
            var name = Path.GetFileNameWithoutExtension(path);
            var item = new AppItem
            {
                Name = name,
                ExecutablePath = path,
                Category = category,
                PaletteVariant = Math.Abs(name.GetHashCode()) % 6,
                IconGlyph = "\uE756",
                BadgeText = category == "بازی‌ها" ? "بازی" : "جدید",
                InstallSizeBytes = File.Exists(path) ? new FileInfo(path).Length : 0,
                Platform = "Windows"
            };
            var (base64Png, accentHex) = string.IsNullOrWhiteSpace(customIconPath)
                ? IconHelper.ExtractIconData(path)
                : IconHelper.ExtractImageData(customIconPath);
            item.IconPngBase64 = base64Png;
            item.AccentColorHex = accentHex;
            Items.Add(item);
            Save();
            return item;
        }

        public AppItem AddAndroidFromPath(string path, string category = "برنامه‌ها", string? customIconPath = null)
        {
            string name = Path.GetFileNameWithoutExtension(path);
            var item = new AppItem
            {
                Name = name,
                ExecutablePath = path,
                Category = category,
                PaletteVariant = Math.Abs(name.GetHashCode()) % 6,
                IconGlyph = "\uE8EA",
                BadgeText = category == "بازی‌ها" ? "بازی" : "Android",
                InstallSizeBytes = File.Exists(path) ? new FileInfo(path).Length : 0,
                Platform = "Android"
            };
            var (base64Png, accentHex) = string.IsNullOrWhiteSpace(customIconPath)
                ? IconHelper.ExtractIconData(path)
                : IconHelper.ExtractImageData(customIconPath);
            item.IconPngBase64 = base64Png;
            item.AccentColorHex = accentHex;
            AndroidItems.Add(item);
            SaveAndroid();
            return item;
        }

        public void Remove(AppItem item)
        {
            if (string.Equals(item.Platform, "Android", StringComparison.OrdinalIgnoreCase))
            {
                AndroidItems.Remove(item);
                SaveAndroid();
            }
            else
            {
                Items.Remove(item);
                Save();
            }
        }

        public void TogglePin(AppItem item)
        {
            item.IsPinned = !item.IsPinned;
            if (string.Equals(item.Platform, "Android", StringComparison.OrdinalIgnoreCase)) SaveAndroid(); else Save();
        }

        public void Launch(AppItem item, bool runAsAdministrator = false)
        {
            if (string.IsNullOrWhiteSpace(item.ExecutablePath) || !File.Exists(item.ExecutablePath))
            {
                return;
            }

            try
            {
                ProcessStartInfo psi;
                if (string.Equals(item.Platform, "Android", StringComparison.OrdinalIgnoreCase))
                {
                    string installer = AppSettingsService.Instance.Current.ApkInstallerPath;
                    if (string.IsNullOrWhiteSpace(installer) || !File.Exists(installer)) return;
                    psi = new ProcessStartInfo(installer, $"\"{item.ExecutablePath}\"") { UseShellExecute = true };
                }
                else
                {
                    psi = new ProcessStartInfo(item.ExecutablePath) { UseShellExecute = true };
                }
                if (runAsAdministrator) psi.Verb = "runas";
                var process = Process.Start(psi);
                item.LastRunAt = DateTimeOffset.Now;
                if (string.Equals(item.Platform, "Android", StringComparison.OrdinalIgnoreCase)) SaveAndroid(); else Save();

                if (process != null)
                {
                    var startTime = DateTimeOffset.Now;
                    process.EnableRaisingEvents = true;
                    process.Exited += (s, e) =>
                    {
                        var elapsed = DateTimeOffset.Now - startTime;
                        void ApplyElapsed()
                        {
                            item.TotalPlayTime += elapsed;
                            if (string.Equals(item.Platform, "Android", StringComparison.OrdinalIgnoreCase)) SaveAndroid(); else Save();
                        }

                        if (_dispatcherQueue is not null)
                        {
                            _dispatcherQueue.TryEnqueue(ApplyElapsed);
                        }
                        else
                        {
                            ApplyElapsed();
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Launch error: " + ex.Message);
            }
        }

        private void Save()
        {
            SaveCollection(Items, _storagePath, "Library");
        }

        private void SaveAndroid() => SaveCollection(AndroidItems, _androidStoragePath, "Android library");

        private static void SaveCollection(ObservableCollection<AppItem> collection, string path, string label)
        {
            try
            {
                var json = JsonSerializer.Serialize(collection.ToList());
                File.WriteAllText(path, json, System.Text.Encoding.UTF8);
            }
            catch (Exception ex) { Debug.WriteLine(label + " save error: " + ex.Message); }
        }

        private void Load(ObservableCollection<AppItem> destination, string path, string platform)
        {
            try
            {
                if (File.Exists(path))
                {
                    var json = File.ReadAllText(path, System.Text.Encoding.UTF8);
                    var items = JsonSerializer.Deserialize<AppItem[]>(json);
                    if (items != null)
                    {
                        bool repaired = false;
                        foreach (var item in items)
                        {
                            if (string.IsNullOrWhiteSpace(item.ExecutablePath))
                            {
                                repaired = true;
                                continue;
                            }
                            item.Platform = platform;
                            if (File.Exists(item.ExecutablePath))
                            {
                                if (string.IsNullOrWhiteSpace(item.IconPngBase64))
                                {
                                    var iconData = IconHelper.ExtractIconData(item.ExecutablePath);
                                    item.IconPngBase64 = iconData.base64Png;
                                    item.AccentColorHex = iconData.accentHex;
                                    repaired = true;
                                }
                                if (item.InstallSizeBytes <= 0)
                                {
                                    item.InstallSizeBytes = new FileInfo(item.ExecutablePath).Length;
                                    repaired = true;
                                }
                            }
                            destination.Add(item);
                        }
                        if (repaired) SaveCollection(destination, path, platform);
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine(platform + " library load error: " + ex.Message); }
        }

    }
}
