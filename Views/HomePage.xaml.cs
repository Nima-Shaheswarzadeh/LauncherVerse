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
    public sealed partial class HomePage : Page
    {
        private readonly AppLibraryService _library = AppLibraryService.Instance;
        private bool _isSubscribed;

        public ObservableCollection<AppItem> PinnedItems { get; } = new();

        public ObservableCollection<AppItem> RecentItems { get; } = new();

        public HomePage()
        {
            InitializeComponent();
            SubscribeToLibrary();
            RefreshViews();
        }

        private void SubscribeToLibrary()
        {
            if (_isSubscribed)
            {
                return;
            }

            _library.Items.CollectionChanged += LibraryItems_CollectionChanged;
            _library.AndroidItems.CollectionChanged += LibraryItems_CollectionChanged;
            foreach (AppItem item in _library.Items.Concat(_library.AndroidItems))
            {
                item.PropertyChanged += LibraryItem_PropertyChanged;
            }

            _isSubscribed = true;
        }

        private void HomePage_Loaded(object sender, RoutedEventArgs e)
        {
            SubscribeToLibrary();
            RefreshViews();
            HeroContent.HorizontalAlignment = AppSettingsService.Instance.Current.IsRightToLeft
                ? HorizontalAlignment.Right
                : HorizontalAlignment.Left;

            Visual visual = ElementCompositionPreview.GetElementVisual(PageContent);
            if (!AppSettingsService.Instance.Current.AnimationsEnabled)
            {
                visual.Opacity = 1.0f;
                visual.Offset = Vector3.Zero;
                return;
            }
            Compositor compositor = visual.Compositor;
            visual.Opacity = 0.0f;
            visual.Offset = new Vector3(0.0f, 16.0f, 0.0f);

            ScalarKeyFrameAnimation fadeAnimation = compositor.CreateScalarKeyFrameAnimation();
            fadeAnimation.InsertKeyFrame(1.0f, 1.0f);
            fadeAnimation.Duration = TimeSpan.FromMilliseconds(260);

            Vector3KeyFrameAnimation slideAnimation = compositor.CreateVector3KeyFrameAnimation();
            slideAnimation.InsertKeyFrame(1.0f, Vector3.Zero);
            slideAnimation.Duration = TimeSpan.FromMilliseconds(260);

            visual.StartAnimation(nameof(Visual.Opacity), fadeAnimation);
            visual.StartAnimation(nameof(Visual.Offset), slideAnimation);
        }

        private void HomePage_Unloaded(object sender, RoutedEventArgs e)
        {
            if (!_isSubscribed)
            {
                return;
            }

            _library.Items.CollectionChanged -= LibraryItems_CollectionChanged;
            _library.AndroidItems.CollectionChanged -= LibraryItems_CollectionChanged;
            foreach (AppItem item in _library.Items.Concat(_library.AndroidItems))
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

            RefreshViews();
        }

        private void LibraryItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName is nameof(AppItem.IsPinned) or nameof(AppItem.LastRunAt))
            {
                RefreshViews();
            }
        }

        private void RefreshViews()
        {
            var allItems = _library.Items.Concat(_library.AndroidItems).ToList();
            ReplaceItems(PinnedItems, allItems.Where(item => item.IsPinned));
            ReplaceItems(
                RecentItems,
                allItems
                    .Where(item => item.LastRunAt.HasValue)
                    .OrderByDescending(item => item.LastRunAt)
                    .Take(6));
        }

        private static void ReplaceItems(
            ObservableCollection<AppItem> target,
            System.Collections.Generic.IEnumerable<AppItem> source)
        {
            target.Clear();
            foreach (AppItem item in source)
            {
                target.Add(item);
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
                AnimateDetails(card, 0.74f, 0.97f);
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

        private void HomeCategoryChip_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not ToggleButton selected) return;
            foreach (ToggleButton chip in HomeCategoryChips.Children.OfType<ToggleButton>())
            {
                chip.IsChecked = ReferenceEquals(chip, selected);
            }
        }
    }
}
