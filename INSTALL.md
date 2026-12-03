# 📦 نصب لانچرورس

پیش‌نمایش عمومی برای ویندوز ۱۰ یا ۱۱، معماری x64. نصاب MSI ۱.۱.۴ است؛ نسخهٔ برنامه، MSIX و ZIP همچنان ۱.۱.۳ هستند. فقط یکی از گزینه‌ها را انتخاب کنید.

- [دانلود MSI](https://github.com/Nima-Shaheswarzadeh/LauncherVerse/releases/download/v1.1.4/LauncherVerse-Setup-1.1.4-x64.msi): مسیر معمول نصب، با میان‌بر Desktop و Start.
- [دانلود MSIX](https://github.com/Nima-Shaheswarzadeh/LauncherVerse/releases/download/v1.1.4/LauncherVerse_1.1.3.0_x64.msix) و [گواهی عمومی ناشر](https://github.com/Nima-Shaheswarzadeh/LauncherVerse/releases/download/v1.1.4/LauncherVerse-Publisher.cer): نصب با Windows App Installer؛ برنامه در فهرست Start ظاهر می‌شود، اما میان‌بر Desktop به‌طور خودکار ساخته نمی‌شود.
- [دانلود ZIP بدون نصب](https://github.com/Nima-Shaheswarzadeh/LauncherVerse/releases/download/v1.1.4/LauncherVerse-Portable-1.1.3-x64.zip): همهٔ فایل‌ها را استخراج و `LauncherVerse.exe` را اجرا کنید.

## نصب MSIX روی رایانهٔ دیگر

۱. بستهٔ MSIX و فایل `LauncherVerse-Publisher.cer` را از همان صفحهٔ انتشار بگیرید. گواهی محلی خودامضاست؛ فقط در صورتی به آن اعتماد کنید که منبع انتشار را می‌شناسید و SHA-256 هر دو فایل با مقادیر زیر یکی است. این دستورها صرفاً فایل‌ها را می‌خوانند:

```powershell
Get-FileHash -Algorithm SHA256 .\LauncherVerse_1.1.3.0_x64.msix, .\LauncherVerse-Publisher.cer
```

| فایل | SHA-256 |
|---|---|
| MSIX | `7A64E99573AC35386FC9E5182A9A3122943D921AA944E6BE261C8F3FA7F13261` |
| CER | `0B7A37DAA9DBB014E4D94214855153A8586FC69BBF487E10BD22516FC22FA9FC` |

نام ناشر در بسته و گواهی `CN=Nima.Sh` و شناسهٔ گواهی `3B6B8E11CF83343C77293AA600E92400221ED238` است. اگر هر مورد متفاوت بود، ادامه ندهید.

۲. اگر ویندوز به ناشر اعتماد ندارد و می‌خواهید MSIX نصب کنید، روی فایل CER دوبار کلیک کنید، **Install Certificate… → Local Machine** را انتخاب کنید و با دسترسی مدیر، محل را روی **Trusted People** بگذارید. گواهی را وارد **Trusted Root Certification Authorities** نکنید.

۳. فایل MSIX را باز کنید و در **Windows App Installer** دکمهٔ **Install** را بزنید. سپس در Start عبارت **LauncherVerse** را جست‌وجو کنید.

اگر رایانهٔ کاری یا آموزشی اجازهٔ نصب یا واردکردن گواهی را نمی‌دهد، تنظیمات امنیتی را تغییر ندهید و از مدیر دستگاه کمک بگیرید. مسیر **MSI** هم در صفحهٔ انتشار موجود است.

[راهنمای رسمی Microsoft دربارهٔ اعتماد به گواهی MSIX](https://learn.microsoft.com/en-us/windows/msix/app-installer/troubleshoot-appinstaller-issues#trusted-certificates)
