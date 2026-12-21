# DeskAlive Multi-Monitor · Unofficial build

## سازندهٔ اصلی DeskAlive · Original creator

**[سجاد پروانه · Sajad Parvaneh (@sajadp)](https://github.com/sajadp)**

این نسخه یک فورک غیررسمی از **[مخزن اصلی DeskAlive](https://github.com/sajadp/deskalive)** است. در این فورک، امکان انتخاب والپیپر جداگانه برای هر مانیتور و نمایش یک والپیپر پیوسته روی دو مانیتور اضافه شده است.

This unofficial fork of **[sajadp/deskalive](https://github.com/sajadp/deskalive)** adds independent wallpapers for two monitors and a shared panoramic mode.

## [دانلود نسخهٔ ویندوز | Download for Windows x64](https://github.com/bootramp/deskalive-multi-monitor/releases)

فایل **`DeskAlive-Multi.exe`** هنوز عمومی نشده است. پس از انتشار، از بخش **Assets** در صفحهٔ بالا دانلودش کنید.

The Windows build is pending publication. Once released, select **`DeskAlive-Multi.exe`** under **Assets**.

This Windows x64 modification is based on [DeskAlive by Sajad Parvaneh](https://github.com/sajadp/deskalive/tree/825f7336ad2c7ad7b0988fd28dafc6b3e29ba13d). See [COPYRIGHT.md](COPYRIGHT.md) before redistribution. The original author has not endorsed this build.

## راهنمای فارسی

این نسخهٔ غیررسمی از یک یا دو نمایشگر پشتیبانی می‌کند. ابتدا نسخهٔ قبلی را از کنار ساعت ویندوز ببندید و با Win + P حالت Extend را انتخاب کنید.

- برای نمایش یک تصویر سراسری، «پیوسته» را بزنید و یک والپیپر انتخاب کنید.
- برای دو تصویر مستقل، ابتدا «نمایشگر اصلی» و تم دلخواه را انتخاب کنید. سپس «نمایشگر دوم» را بزنید و تم دیگری انتخاب کنید.
- «فعال‌کردن والپیپر» را بزنید. برای تغییر بعدی، تنظیمات را از کنار ساعت باز کنید.

انتخاب‌ها به نقش اصلی و دوم در ویندوز وابسته‌اند. تنظیمات عملکرد و شعاع جزیره مشترک‌اند. نام تم‌ها و مسیر عکس‌های انتخابی در فایل محلی زیر ذخیره می‌شوند، حتی اگر اجرای خودکار خاموش باشد.

## Usage

Quit any existing DeskAlive instance from the system tray. Set Windows to Extend using Win + P. Choose Span for a continuous wallpaper, or select Primary and Secondary in turn and pick a theme for each. Activate the wallpaper once. Display assignments follow Windows primary and secondary roles. Power settings and island radius are shared.

Theme IDs and selected photo paths are stored in %LOCALAPPDATA%\DeskAlive\displays.json independently of launch at sign-in. Close the app and remove this file to reset display assignments.

## Build and verification

On Windows x64 with the .NET Framework 4.x compiler, open PowerShell in the source directory and run the following.

```powershell
.\build.ps1 -Test
```

The build produces DeskAlive.exe. The separately packaged executable is named DeskAlive-Multi.exe. The original update checker points to upstream releases, which may omit these changes.

Rendering and simulated independent display tests passed. Physical dual-monitor attachment and mixed DPI setups remain unverified. The upstream acceptance script assumes one display. The original documentation describes the upstream release.
