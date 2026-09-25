using System;
using System.IO;
using System.Text.Json;
using LauncherVerse.Models;

namespace LauncherVerse.Services
{
    public sealed class AppSettingsService
    {
        private static readonly Lazy<AppSettingsService> LazyInstance = new(() => new AppSettingsService());
        public static AppSettingsService Instance => LazyInstance.Value;

        private readonly string _storagePath;
        public AppSettings Current { get; private set; }

        private AppSettingsService()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "LauncherVerse");
            Directory.CreateDirectory(folder);
            _storagePath = Path.Combine(folder, "settings.json");
            Current = Load();
        }

        public void Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(Current, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_storagePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Settings save error: " + ex.Message);
            }
        }

        private AppSettings Load()
        {
            try
            {
                if (File.Exists(_storagePath))
                {
                    string json = File.ReadAllText(_storagePath);
                    return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Settings load error: " + ex.Message);
            }

            return new AppSettings();
        }
    }
}
