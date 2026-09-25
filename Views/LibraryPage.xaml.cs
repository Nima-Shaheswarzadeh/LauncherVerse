using LauncherVerse.Models;
using LauncherVerse.Services;
using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Input;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Numerics;

namespace LauncherVerse.Views
{
    public sealed partial class LibraryPage : Page
    {
        private readonly AppLibraryService _library = AppLibraryService.Instance;
        private string _selectedCategory = "همه";
        private bool _isSubscribed;

        public ObservableCollection<AppItem> FilteredItems { get; } = new();

        public LibraryPage()
        {
            InitializeComponent();
            SubscribeToLibrary();
            RefreshLibrary();
        }

        private void SubscribeToLibrary()
        {
            if (_isSubscribed)
            {
                return;
            }

            _library.Items.CollectionChanged += LibraryItems_CollectionChanged;
            foreach (AppItem item in _library.Items)
            {
                item.PropertyChanged += LibraryItem_PropertyChanged;
            }

            _isSubscribed = true;
        }

        private void LibraryPage_Loaded(object sender, RoutedEventArgs e)
        {
            SubscribeToLibrary();
            RefreshLibrary();
            ApplyViewMode();
        }

        private void LibraryPage_Unloaded(object sender, RoutedEventArgs e)
        {
            if (!_isSubscribed)
            {
                return;
            }

            _library.Items.CollectionChanged -= LibraryItems_CollectionChanged;
            foreach (AppItem item in _library.Items)
            {
                item.PropertyChanged -= LibraryItem_PropertyChanged;
            }

            _isSubscribed = false;
        }

        private void LibraryItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems is not null)
            {
                foreach (AppItem item in e.OldItems)
                {
                    item.PropertyChanged -= LibraryItem_PropertyChanged;
                }
            }

            if (e.NewItems is not null)
            {
                foreach (AppItem item in e.NewItems)
                {
                    item.PropertyChanged += LibraryItem_PropertyChanged;
                }
            }

            RefreshLibrary();
        }

        private void LibraryItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(AppItem.IsPinned) or nameof(AppItem.LastRunAt))
            {
                RefreshLibrary();
            }
        }

        private void CategoryChip_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not ToggleButton selected)
            {
                return;
            }

            foreach (ToggleButton chip in CategoryFilters.Children.OfType<ToggleButton>())
            {
                chip.IsChecked = ReferenceEquals(chip, selected);
            }

            _selectedCategory = selected.Tag?.ToString() ?? "همه";
            RefreshLibrary();
        }

        private void RefreshLibrary()
        {
            var items = _selectedCategory switch
            {
                "همه" => _library.Items.AsEnumerable(),
                "سنجاق‌شده" => _library.Items.Where(item => item.IsPinned),
                _ => _library.Items.Where(item => item.Category == _selectedCategory)
            };

            FilteredItems.Clear();
            foreach (AppItem item in items)
            {
                FilteredItems.Add(item);
            }
        }

        private void LibraryGrid_Loaded(object sender, RoutedEventArgs e) => ApplyViewMode();

        private void ApplyViewMode()
        {
            if (LibraryGrid is null) return;
            string mode = AppSettingsService.Instance.Current.LibraryViewMode;
            string templateKey = mode switch { "گرید" => "CompactLibraryCardTemplate", "فهرست" => "RowLibraryCardTemplate", _ => "LibraryCardTemplate" };
            LibraryGrid.ItemTemplate = (DataTemplate)Resources[templateKey];
            if (LibraryGrid.ItemsPanelRoot is ItemsWrapGrid wrap)
            {
                wrap.ItemWidth = mode switch { "گرید" => 298, "فهرست" => 574, _ => 224 };
                wrap.ItemHeight = mode switch { "گرید" => 126, "فهرست" => 86, _ => 322 };
            }
        }

        private void DetailsLayer_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement details)
            {
                Visual visual = ElementCompositionPreview.GetElementVisual(details);
                visual.CenterPoint = new Vector3(
                    (float)details.ActualWidth / 2.0f,
                    (float)details.ActualHeight,
                    0.0f);
                visual.Scale = new Vector3(0.97f, 0.97f, 1.0f);
            }
        }

        private void Card_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            if (sender is FrameworkElement card &&
                card.FindName("GlowBorder") is Border glow &&
                glow.BorderBrush is Microsoft.UI.Xaml.Media.LinearGradientBrush brush &&
                brush.RelativeTransform is Microsoft.UI.Xaml.Media.RotateTransform rotate)
            {
                if (!AppSettingsService.Instance.Current.AnimationsEnabled)
                {
                    glow.Opacity = 1;
                    return;
                }

                var spin = new Microsoft.UI.Xaml.Media.Animation.Storyboard();
                var angleAnimation = new Microsoft.UI.Xaml.Media.Animation.DoubleAnimation
                {
                    From = 0,
                    To = 360,
                    Duration = TimeSpan.FromSeconds(2),
                    RepeatBehavior = Microsoft.UI.Xaml.Media.Animation.RepeatBehavior.Forever
                };
                Microsoft.UI.Xaml.Media.Animation.Storyboard.SetTarget(angleAnimation, rotate);
                Microsoft.UI.Xaml.Media.Animation.Storyboard.SetTargetProperty(angleAnimation, "Angle");
                spin.Children.Add(angleAnimation);
                glow.Tag = spin;
                spin.Begin();
                glow.Opacity = 1;

                AnimateCardScale(card, 1.035f);
                AnimateDetails(card, 1.0f, 1.0f);
            }
        }

        private void Card_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            if (sender is FrameworkElement card &&
                card.FindName("GlowBorder") is Border glow)
            {
                glow.Opacity = 0;
                if (glow.Tag is Microsoft.UI.Xaml.Media.Animation.Storyboard storyboard)
                {
                    storyboard.Stop();
                }

                AnimateCardScale(card, 1.0f);
                AnimateDetails(card, 0.78f, 0.97f);
            }
        }

        private static void AnimateCardScale(FrameworkElement card, float targetScale)
        {
            Visual visual = ElementCompositionPreview.GetElementVisual(card);
            visual.CenterPoint = new Vector3(
                (float)card.ActualWidth / 2.0f,
                (float)card.ActualHeight / 2.0f,
                0.0f);

            Vector3KeyFrameAnimation animation = visual.Compositor.CreateVector3KeyFrameAnimation();
            animation.InsertKeyFrame(1.0f, new Vector3(targetScale, targetScale, 1.0f));
            animation.Duration = TimeSpan.FromMilliseconds(180);
            visual.StartAnimation(nameof(Visual.Scale), animation);
        }

        private static void AnimateDetails(FrameworkElement card, float targetOpacity, float targetScale)
        {
            if (card.FindName("DetailsLayer") is not FrameworkElement details)
            {
                return;
            }

            Visual visual = ElementCompositionPreview.GetElementVisual(details);
            ScalarKeyFrameAnimation opacityAnimation = visual.Compositor.CreateScalarKeyFrameAnimation();
            opacityAnimation.InsertKeyFrame(1.0f, targetOpacity);
            opacityAnimation.Duration = TimeSpan.FromMilliseconds(180);

            Vector3KeyFrameAnimation scaleAnimation = visual.Compositor.CreateVector3KeyFrameAnimation();
            scaleAnimation.InsertKeyFrame(1.0f, new Vector3(targetScale, targetScale, 1.0f));
            scaleAnimation.Duration = TimeSpan.FromMilliseconds(180);

            visual.StartAnimation(nameof(Visual.Opacity), opacityAnimation);
            visual.StartAnimation(nameof(Visual.Scale), scaleAnimation);
        }

        private void LaunchButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { DataContext: AppItem item })
            {
                _library.Launch(item);
            }
        }

        private void LaunchAsAdministratorButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { DataContext: AppItem item }) _library.Launch(item, true);
        }

        private void TogglePinButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { DataContext: AppItem item })
            {
                _library.TogglePin(item);
            }
        }

        private async void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not FrameworkElement { DataContext: AppItem item })
            {
                return;
            }

            ContentDialog dialog = new()
            {
                Title = AppSettingsService.Instance.Current.Language == "English" ? "Remove app" : "حذف برنامه",
                Content = AppSettingsService.Instance.Current.Language == "English" ? "Remove this app from the library?" : "برنامه از کتابخانه حذف شود؟",
                PrimaryButtonText = AppSettingsService.Instance.Current.Language == "English" ? "Remove" : "تأیید",
                CloseButtonText = AppSettingsService.Instance.Current.Language == "English" ? "Cancel" : "انصراف",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = XamlRoot
            };

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                _library.Remove(item);
            }
        }

        private void TogglePinMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: AppItem item })
            {
                _library.TogglePin(item);
            }
        }
    }
}
