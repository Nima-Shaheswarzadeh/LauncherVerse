namespace LauncherVerse.Models
{
    public class AppSettings
    {
        public bool IsRightToLeft { get; set; } = true;
        public bool SoundEnabled { get; set; } = true;
        public bool AnimationsEnabled { get; set; } = true;
        public string Language { get; set; } = "فارسی";
        public string BackgroundEffect { get; set; } = "Mica";
        public string LibraryViewMode { get; set; } = "پوستری";
        public double InterfaceScale { get; set; } = 1.0;
        public double FontScale { get; set; } = 1.0;
        public string AdbPath { get; set; } = string.Empty;
        public string WsaPath { get; set; } = string.Empty;
        public string ApkInstallerPath { get; set; } = string.Empty;
        public string FileManagerPath { get; set; } = string.Empty;
    }
}
