using System.Collections.Generic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace LauncherVerse.Services
{
    public static class LocalizationService
    {
        private static readonly Dictionary<string, string> FaToEn = new()
        {
            ["خانه"] = "Home", ["کتابخانه"] = "Library", ["فضای اندروید"] = "Android Space", ["تنظیمات"] = "Settings",
            ["افزودن برنامه یا بازی"] = "Add app or game", ["کنترل‌های سیستم"] = "System controls", ["صدای سیستم"] = "System volume",
            ["وای‌فای"] = "Wi-Fi", ["بلوتوث"] = "Bluetooth", ["مزاحم نشوید"] = "Do not disturb",
            ["اجرا"] = "Launch", ["سنجاق"] = "Pin", ["حذف"] = "Delete", ["حذف از کتابخانه"] = "Remove from library",
            ["تغییر وضعیت سنجاق"] = "Toggle pin", ["کتابخانهٔ شما، یک‌جا"] = "Your library, all in one place",
            ["به LauncherVerse خوش آمدید"] = "Welcome to LauncherVerse",
            ["برنامه‌ها و بازی‌های محبوبتان را سریع پیدا کنید، اجرا کنید و همیشه در دسترس نگه دارید."] = "Find and launch your favorite apps and games, and keep them close at hand.",
            ["همه"] = "All", ["بازی‌ها"] = "Games", ["برنامه‌ها"] = "Apps", ["اخیراً اضافه‌شده"] = "Recently added",
            ["پراستفاده‌ها"] = "Most used", ["سرگرمی"] = "Entertainment", ["ابزارها"] = "Tools", ["اخیر"] = "Recent",
            ["سنجاق‌شده‌ها"] = "Pinned", ["فعالیت‌های اخیر"] = "Recent activity", ["بازی‌های سنجاق‌شده"] = "Pinned games",
            ["برنامه‌ها و بازی‌های خود را مدیریت و اجرا کنید."] = "Manage and launch your apps and games.",
            ["نمای یکپارچهٔ برنامه‌ها و ابزارهای Android"] = "A unified view of Android apps and tools",
            ["جست‌وجو در برنامه‌ها..."] = "Search apps...", ["دستگاه متصل"] = "Connected device",
            ["کنترلری پیدا نشد"] = "No controller found", ["دسترسی سریع"] = "Quick Actions", ["نصب APK"] = "Install APK",
            ["مدیریت فایل"] = "File manager", ["مدیریت فایل‌ها"] = "File manager", ["استفاده از رم سیستم"] = "System memory usage",
            ["حالت Android — در حال بررسی"] = "Android status — checking", ["وضعیت سرویس در حال خواندن است"] = "Reading service status",
            ["دسته‌بندی حجم کتابخانه"] = "Library storage by category", ["ظاهر و حرکت"] = "Appearance and motion",
            ["افکت پس‌زمینه و انیمیشن‌های رابط"] = "Background effect and interface animations", ["افکت پس‌زمینه"] = "Background effect",
            ["نمای کتابخانه"] = "Library view", ["بدون افکت"] = "No effect", ["کارت پوستری"] = "Poster cards",
            ["گرید فشرده"] = "Compact grid", ["فهرست افقی"] = "Horizontal list", ["انیمیشن‌های نرم"] = "Smooth animations",
            ["صدای تعامل کنترل‌ها"] = "Control interaction sounds", ["زبان و چیدمان"] = "Language and layout",
            ["جهت متن‌ها، منوها و زبان ناوبری"] = "Text, menu, and navigation direction", ["زبان"] = "Language",
            ["فارسی"] = "Persian", ["چیدمان راست‌چین"] = "Right-to-left layout", ["ابزارهای Android Space"] = "Android Space tools",
            ["مسیر برنامه‌ای که هر میان‌بر باید اجرا کند را انتخاب کن."] = "Choose the program each shortcut should launch.",
            ["انتخاب نشده"] = "Not selected", ["انتخاب"] = "Browse", ["نسخهٔ بتا"] = "Beta version",
            ["این برنامه در حال توسعه و ساخت است و نمای فعلی مربوط به نسخهٔ بتا است."] = "This app is under active development and the current experience is a beta version.",
            ["ساخته شده توسط نیما شهسوارزاده"] = "Created by Nima Shaheswarzadeh",
            ["پروژه‌ها و اطلاعات بیشتر را در GitHub و وب‌سایت سازنده ببینید."] = "See more projects and information on the creator's GitHub and website.",
            ["وب‌سایت"] = "Website", ["دیدن GitHub"] = "View GitHub", ["دیدن وب‌سایت"] = "View website",
            ["مشاهدهٔ صفحهٔ GitHub"] = "Open GitHub profile", ["مشاهدهٔ وب‌سایت سازنده"] = "Open creator website",
            ["LauncherVerse را مطابق سلیقه، زبان و ابزارهای خودت تنظیم کن."] = "Customize LauncherVerse to match your preferences, language, and tools.",
            ["مقیاس و خوانایی"] = "Scale and readability", ["اندازهٔ رابط و نوشته‌ها را جداگانه تنظیم کنید."] = "Adjust interface and text size independently.",
            ["ابعاد رابط"] = "Interface scale", ["اندازهٔ فونت"] = "Font size",
            ["روی اندازهٔ پنل‌ها، کارت‌ها و فاصله‌ها اثر می‌گذارد."] = "Changes panels, cards, and spacing.",
            ["فقط خوانایی متن‌ها و کنترل‌ها را تغییر می‌دهد."] = "Changes only text and control readability.",
            ["بازنشانی مقیاس"] = "Reset scale", ["اجرا به‌عنوان مدیر سیستم"] = "Run as administrator",
            ["افزودن"] = "Add", ["لغو"] = "Cancel", ["فایل را انتخاب کنید"] = "Choose a file", ["انتخاب فایل"] = "Choose file",
            ["دسته‌بندی"] = "Category", ["انتخاب دستی آیکون"] = "Choose icon manually", ["خودکار"] = "Automatic", ["دستی"] = "Manual",
            ["انتخاب تصویر"] = "Choose image", ["حذف برنامه"] = "Remove app", ["برنامه از کتابخانه حذف شود؟"] = "Remove this app from the library?",
            ["تأیید"] = "Remove", ["انصراف"] = "Cancel"
        };

        private static readonly Dictionary<string, string> EnToFa = BuildReverse();

        public static void Apply(DependencyObject root, bool english, FlowDirection direction)
        {
            if (root is FrameworkElement element) element.FlowDirection = direction;
            ApplyNode(root, english ? FaToEn : EnToFa);
        }

        public static string Translate(string text, bool english)
        {
            var dictionary = english ? FaToEn : EnToFa;
            return dictionary.TryGetValue(text, out string? translated) ? translated : text;
        }

        private static void ApplyNode(DependencyObject node, IReadOnlyDictionary<string, string> dictionary)
        {
            if (node is TextBlock textBlock) textBlock.Text = Map(textBlock.Text, dictionary);
            if (node is ContentControl contentControl && contentControl.Content is string content) contentControl.Content = Map(content, dictionary);
            if (node is TextBox textBox)
            {
                if (textBox.Header is string header) textBox.Header = Map(header, dictionary);
                textBox.PlaceholderText = Map(textBox.PlaceholderText, dictionary);
            }
            if (node is ComboBox comboBox && comboBox.Header is string comboHeader) comboBox.Header = Map(comboHeader, dictionary);
            if (node is ToggleSwitch toggle)
            {
                if (toggle.Header is string toggleHeader) toggle.Header = Map(toggleHeader, dictionary);
                if (toggle.OnContent is string onContent) toggle.OnContent = Map(onContent, dictionary);
                if (toggle.OffContent is string offContent) toggle.OffContent = Map(offContent, dictionary);
            }
            if (node is AutoSuggestBox suggestBox) suggestBox.PlaceholderText = Map(suggestBox.PlaceholderText, dictionary);
            if (node is InfoBar infoBar)
            {
                infoBar.Title = Map(infoBar.Title, dictionary);
                infoBar.Message = Map(infoBar.Message, dictionary);
            }
            if (ToolTipService.GetToolTip(node) is string toolTip) ToolTipService.SetToolTip(node, Map(toolTip, dictionary));

            int count = VisualTreeHelper.GetChildrenCount(node);
            for (int i = 0; i < count; i++) ApplyNode(VisualTreeHelper.GetChild(node, i), dictionary);
        }

        private static string Map(string? value, IReadOnlyDictionary<string, string> dictionary)
            => value is not null && dictionary.TryGetValue(value, out string? translated) ? translated : value ?? string.Empty;

        private static Dictionary<string, string> BuildReverse()
        {
            Dictionary<string, string> result = new();
            foreach (var pair in FaToEn) result[pair.Value] = pair.Key;
            return result;
        }
    }
}
