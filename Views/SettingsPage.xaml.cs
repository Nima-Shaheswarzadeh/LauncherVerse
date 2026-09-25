using System;
using System.Numerics;
using LauncherVerse.Services;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;

namespace LauncherVerse.Views
{
    public sealed partial class SettingsPage : Page
    {
        private readonly AppSettingsService _settings = AppSettingsService.Instance;
        private bool _isReady;

        public SettingsPage() => InitializeComponent();

        private void SettingsPage_Loaded(object sender, RoutedEventArgs e)
        {
            var settings = _settings.Current;
            AnimationsToggle.IsOn = settings.AnimationsEnabled;
            SoundToggle.IsOn = settings.SoundEnabled;
            RtlToggle.IsOn = settings.IsRightToLeft;
            SelectByTag(BackgroundEffectComboBox, settings.BackgroundEffect);
            SelectByTag(LibraryViewModeComboBox, settings.LibraryViewMode);
            SelectByTag(LanguageComboBox, settings.Language);
            ApplyLocalizedOptions();
            AdbPathTextBox.Text = settings.AdbPath;
            WsaPathTextBox.Text = settings.WsaPath;
            ApkInstallerPathTextBox.Text = settings.ApkInstallerPath;
            FileManagerPathTextBox.Text = settings.FileManagerPath;
            InterfaceScaleSlider.Value = settings.InterfaceScale * 100;
            FontScaleSlider.Value = settings.FontScale * 100;
            UpdateScaleLabels();
            _isReady = true;

            if (settings.AnimationsEnabled)
            {
                Visual visual = ElementCompositionPreview.GetElementVisual(SettingsContent);
                visual.Opacity = 0;
                visual.Offset = new Vector3(0, 18, 0);
                Compositor compositor = visual.Compositor;
                ScalarKeyFrameAnimation fade = compositor.CreateScalarKeyFrameAnimation();
                fade.InsertKeyFrame(1, 1); fade.Duration = TimeSpan.FromMilliseconds(280);
                Vector3KeyFrameAnimation slide = compositor.CreateVector3KeyFrameAnimation();
                slide.InsertKeyFrame(1, Vector3.Zero); slide.Duration = TimeSpan.FromMilliseconds(280);
                visual.StartAnimation(nameof(Visual.Opacity), fade);
                visual.StartAnimation(nameof(Visual.Offset), slide);
            }
        }

        private void ScaleSlider_ValueChanged(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            UpdateScaleLabels();
            if (!_isReady) return;
            _settings.Current.InterfaceScale = InterfaceScaleSlider.Value / 100.0;
            _settings.Current.FontScale = FontScaleSlider.Value / 100.0;
            SaveAndApply();
        }

        private void ResetScale_Click(object sender, RoutedEventArgs e)
        {
            InterfaceScaleSlider.Value = 100;
            FontScaleSlider.Value = 100;
        }

        private void UpdateScaleLabels()
        {
            if (InterfaceScaleValue is null || FontScaleValue is null) return;
            InterfaceScaleValue.Text = $"{InterfaceScaleSlider.Value:0}%";
            FontScaleValue.Text = $"{FontScaleSlider.Value:0}%";
        }

        private void SettingToggle_Toggled(object sender, RoutedEventArgs e)
        {
            if (!_isReady) return;
            _settings.Current.AnimationsEnabled = AnimationsToggle.IsOn;
            _settings.Current.SoundEnabled = SoundToggle.IsOn;
            _settings.Current.IsRightToLeft = RtlToggle.IsOn;
            SaveAndApply();
        }

        private void SettingComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isReady) return;
            string previousLanguage = _settings.Current.Language;
            _settings.Current.BackgroundEffect = SelectedTag(BackgroundEffectComboBox);
            _settings.Current.LibraryViewMode = SelectedTag(LibraryViewModeComboBox);
            _settings.Current.Language = SelectedTag(LanguageComboBox);
            if (previousLanguage != _settings.Current.Language)
            {
                _settings.Current.IsRightToLeft = _settings.Current.Language != "English";
                _isReady = false;
                RtlToggle.IsOn = _settings.Current.IsRightToLeft;
                _isReady = true;
            }
            ApplyLocalizedOptions();
            SaveAndApply();
        }

        private async void BrowseTool_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { Tag: string key }) return;
            var picker = new Windows.Storage.Pickers.FileOpenPicker();
            IntPtr hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindowInstance);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
            foreach (string extension in new[] { ".exe", ".bat", ".cmd", ".lnk" }) picker.FileTypeFilter.Add(extension);
            var file = await picker.PickSingleFileAsync();
            if (file is null) return;

            switch (key)
            {
                case "AdbPath": _settings.Current.AdbPath = file.Path; AdbPathTextBox.Text = file.Path; break;
                case "WsaPath": _settings.Current.WsaPath = file.Path; WsaPathTextBox.Text = file.Path; break;
                case "ApkInstallerPath": _settings.Current.ApkInstallerPath = file.Path; ApkInstallerPathTextBox.Text = file.Path; break;
                case "FileManagerPath": _settings.Current.FileManagerPath = file.Path; FileManagerPathTextBox.Text = file.Path; break;
            }
            _settings.Save();
        }

        private void SaveAndApply()
        {
            _settings.Save();
            if (App.MainWindowInstance is MainWindow window) window.ApplySettings();
            LocalizationService.Apply(this,
                _settings.Current.Language == "English",
                _settings.Current.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight);
        }

        private void ApplyLocalizedOptions()
        {
            bool english = _settings.Current.Language == "English";
            foreach (ComboBoxItem item in BackgroundEffectComboBox.Items)
            {
                item.Content = item.Tag?.ToString() == "None" ? (english ? "No effect" : "بدون افکت") : item.Tag;
            }
            foreach (ComboBoxItem item in LibraryViewModeComboBox.Items)
            {
                item.Content = item.Tag?.ToString() switch
                {
                    "پوستری" => english ? "Poster cards" : "کارت پوستری",
                    "گرید" => english ? "Compact grid" : "گرید فشرده",
                    "فهرست" => english ? "Horizontal list" : "فهرست افقی",
                    _ => item.Content
                };
            }
            foreach (ComboBoxItem item in LanguageComboBox.Items)
            {
                item.Content = item.Tag?.ToString() == "English" ? "English" : (english ? "Persian" : "فارسی");
            }
        }

        private static string SelectedTag(ComboBox comboBox) => (comboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? string.Empty;

        private static void SelectByTag(ComboBox comboBox, string tag)
        {
            foreach (ComboBoxItem item in comboBox.Items)
            {
                if (item.Tag?.ToString() == tag) { comboBox.SelectedItem = item; return; }
            }
            comboBox.SelectedIndex = 0;
        }
    }
}
