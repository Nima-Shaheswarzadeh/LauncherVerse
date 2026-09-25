using LauncherVerse.Views;
using LauncherVerse.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Diagnostics;
using System.IO;
using Windows.Devices.Radios;

namespace LauncherVerse
{
    public sealed partial class MainWindow : Window
    {
        private bool _syncingVolume;
        private bool _syncingRadios;
        private string _globalAppPath = string.Empty;
        private string _globalIconPath = string.Empty;

        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            if (AppWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter presenter)
            {
                presenter.Maximize();
            }
            ApplySettings();
            ContentFrame.Navigated += ContentFrame_Navigated;
            InitializeSystemControls();

            RootNavigationView.SelectedItem = HomeNavigationItem;
            NavigateTo(typeof(HomePage));
        }

        public void ApplySettings()
        {
            var settings = AppSettingsService.Instance.Current;
            FlowDirection direction = settings.IsRightToLeft
                ? FlowDirection.RightToLeft
                : FlowDirection.LeftToRight;

            RootLayout.FlowDirection = direction;
            RootNavigationView.FlowDirection = direction;
            ContentFrame.FlowDirection = direction;
            RootNavigationView.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
            ContentFrame.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
            ApplyContentScale();
            ElementSoundPlayer.State = settings.SoundEnabled
                ? ElementSoundPlayerState.On
                : ElementSoundPlayerState.Off;

            SystemBackdrop = settings.BackgroundEffect switch
            {
                "Acrylic" => new DesktopAcrylicBackdrop(),
                "None" => null,
                _ => new MicaBackdrop()
            };

            bool english = settings.Language == "English";
            HomeNavigationItem.Content = english ? "Home" : "خانه";
            LibraryNavigationItem.Content = english ? "Library" : "کتابخانه";
            AndroidNavigationItem.Content = english ? "Android Space" : "فضای اندروید";
            SettingsNavigationItem.Content = english ? "Settings" : "تنظیمات";
            ToolTipService.SetToolTip(GlobalAddButton, english ? "Add app or game" : "افزودن برنامه یا بازی");
            LocalizationService.Apply(SystemControlsPane, english, direction);
            if (ContentFrame.Content is DependencyObject page)
            {
                LocalizationService.Apply(page, english, direction);
            }
        }

        private void ContentScaleHost_SizeChanged(object sender, SizeChangedEventArgs e) => ApplyContentScale();

        private void ApplyContentScale()
        {
            if (ContentScaleHost is null || ContentFrame is null || ContentScaleTransform is null) return;
            double scale = Math.Clamp(AppSettingsService.Instance.Current.InterfaceScale, 0.8, 1.25);
            ContentScaleTransform.ScaleX = scale;
            ContentScaleTransform.ScaleY = scale;
            ContentFrame.Width = ContentScaleHost.ActualWidth > 0 ? ContentScaleHost.ActualWidth / scale : double.NaN;
            ContentFrame.Height = ContentScaleHost.ActualHeight > 0 ? ContentScaleHost.ActualHeight / scale : double.NaN;
            ContentFrame.FontSize = 14 * Math.Clamp(AppSettingsService.Instance.Current.FontScale, 0.85, 1.4);
        }

        private void RootNavigationView_SelectionChanged(
            NavigationView sender,
            NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItemContainer is not NavigationViewItem selectedItem)
            {
                return;
            }

            Type? pageType = selectedItem.Tag?.ToString() switch
            {
                "Home" => typeof(HomePage),
                "Library" => typeof(LibraryPage),
                "AndroidSpace" => typeof(AndroidSpacePage),
                "Settings" => typeof(SettingsPage),
                _ => null
            };

            if (pageType is not null)
            {
                NavigateTo(pageType);
            }
        }

        private async void GlobalAddButton_Click(object sender, RoutedEventArgs e)
        {
            bool android = (RootNavigationView.SelectedItem as NavigationViewItem)?.Tag?.ToString() == "AndroidSpace";
            bool english = AppSettingsService.Instance.Current.Language == "English";
            GlobalAddDialog.Title = english ? "Add app or game" : "افزودن برنامه یا بازی";
            GlobalAddDialog.PrimaryButtonText = english ? "Add" : "افزودن";
            GlobalAddDialog.CloseButtonText = english ? "Cancel" : "لغو";
            GlobalAddPlatformText.Text = english
                ? (android ? "Add an app or game to Android Space" : "Add a Windows app or game")
                : (android ? "افزودن برنامه یا بازی به فضای اندروید" : "افزودن برنامه یا بازی ویندوزی");
            LocalizationService.Apply(GlobalAddDialog.Content as DependencyObject ?? RootLayout, english,
                AppSettingsService.Instance.Current.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight);
            _globalAppPath = string.Empty;
            _globalIconPath = string.Empty;
            GlobalAppPathTextBox.Text = string.Empty;
            GlobalIconPathTextBox.Text = string.Empty;
            GlobalCategoryComboBox.SelectedIndex = 0;
            foreach (ComboBoxItem categoryItem in GlobalCategoryComboBox.Items)
            {
                string key = categoryItem.Tag?.ToString() ?? string.Empty;
                categoryItem.Content = english ? key switch
                {
                    "برنامه‌ها" => "Apps", "بازی‌ها" => "Games", "سرگرمی" => "Entertainment", "ابزارها" => "Tools", _ => key
                } : key;
            }
            GlobalManualIconToggle.IsOn = false;
            GlobalAddDialog.IsPrimaryButtonEnabled = false;
            await GlobalAddDialog.ShowAsync();
        }

        private async void GlobalPickAppFile_Click(object sender, RoutedEventArgs e)
        {
            bool android = (RootNavigationView.SelectedItem as NavigationViewItem)?.Tag?.ToString() == "AndroidSpace";
            var picker = new Windows.Storage.Pickers.FileOpenPicker();
            IntPtr hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
            if (android)
            {
                picker.FileTypeFilter.Add(".apk");
            }
            else
            {
                picker.FileTypeFilter.Add(".exe");
                picker.FileTypeFilter.Add(".lnk");
            }
            var file = await picker.PickSingleFileAsync();
            if (file is null) return;
            _globalAppPath = file.Path;
            GlobalAppPathTextBox.Text = file.Path;
            GlobalAddDialog.IsPrimaryButtonEnabled = true;
        }

        private async void GlobalPickIconFile_Click(object sender, RoutedEventArgs e)
        {
            var picker = new Windows.Storage.Pickers.FileOpenPicker();
            IntPtr hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);
            picker.FileTypeFilter.Add(".png");
            picker.FileTypeFilter.Add(".jpg");
            picker.FileTypeFilter.Add(".jpeg");
            var file = await picker.PickSingleFileAsync();
            if (file is null) return;
            _globalIconPath = file.Path;
            GlobalIconPathTextBox.Text = file.Path;
        }

        private void GlobalManualIconToggle_Toggled(object sender, RoutedEventArgs e)
            => GlobalManualIconPanel.Visibility = GlobalManualIconToggle.IsOn ? Visibility.Visible : Visibility.Collapsed;

        private void GlobalAddDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            if (string.IsNullOrWhiteSpace(_globalAppPath))
            {
                args.Cancel = true;
                return;
            }

            string category = (GlobalCategoryComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "برنامه‌ها";
            string? iconPath = GlobalManualIconToggle.IsOn && !string.IsNullOrWhiteSpace(_globalIconPath) ? _globalIconPath : null;
            bool android = (RootNavigationView.SelectedItem as NavigationViewItem)?.Tag?.ToString() == "AndroidSpace";
            if (android)
            {
                AppLibraryService.Instance.AddAndroidFromPath(_globalAppPath, category, iconPath);
            }
            else
            {
                AppLibraryService.Instance.AddFromPath(_globalAppPath, category, iconPath);
            }
        }

        private async void InitializeSystemControls()
        {
            _syncingVolume = true;
            double value = SystemVolumeService.GetVolumePercent();
            SystemVolumeSlider.Value = value;
            _syncingVolume = false;
            _syncingRadios = true;
            WifiToggle.IsChecked = await SystemRadioService.IsEnabledAsync(RadioKind.WiFi);
            BluetoothToggle.IsChecked = await SystemRadioService.IsEnabledAsync(RadioKind.Bluetooth);
            _syncingRadios = false;
        }

        private void SystemVolumeSlider_ValueChanged(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            if (!_syncingVolume) SystemVolumeService.SetVolumePercent(e.NewValue);
        }

        private async void WifiToggle_Click(object sender, RoutedEventArgs e)
        {
            if (!_syncingRadios) await SystemRadioService.SetEnabledAsync(RadioKind.WiFi, WifiToggle.IsChecked == true);
        }

        private async void BluetoothToggle_Click(object sender, RoutedEventArgs e)
        {
            if (!_syncingRadios) await SystemRadioService.SetEnabledAsync(RadioKind.Bluetooth, BluetoothToggle.IsChecked == true);
        }

        private async void DoNotDisturbButton_Click(object sender, RoutedEventArgs e)
        {
            await Windows.System.Launcher.LaunchUriAsync(new Uri("ms-settings:quiethours"));
        }

        private void ContentFrame_Navigated(object sender, Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            DispatcherQueue.TryEnqueue(ApplySettings);
        }

        private void NavigateTo(Type pageType)
        {
            if (ContentFrame.SourcePageType != pageType)
            {
                ContentFrame.Navigate(pageType);
            }
        }
    }
}
