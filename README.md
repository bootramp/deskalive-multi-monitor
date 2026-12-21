# DeskAlive Multi-Monitor · Unofficial build

## سازندهٔ اصلی DeskAlive · Original creator

**[سجاد پروانه · Sajad Parvaneh (@sajadp)](https://github.com/sajadp)**

این نسخه یک فورک غیررسمی از **[مخزن اصلی DeskAlive](https://github.com/sajadp/deskalive)** است. در این فورک، امکان انتخاب والپیپر جداگانه برای هر مانیتور و نمایش یک والپیپر پیوسته روی دو مانیتور اضافه شده است.

This unofficial fork of **[sajadp/deskalive](https://github.com/sajadp/deskalive)** adds independent wallpapers for two monitors and a shared panoramic mode.

## [دانلود مستقیم نسخهٔ ویندوز | Download Windows x64 EXE](https://github.com/bootramp/deskalive-multi-monitor/releases/download/v0.3.1-multi.1/DeskAlive-Multi.exe)

**DeskAlive-Multi.exe** · 23.3 MB · [v0.3.1-multi.1](https://github.com/bootramp/deskalive-multi-monitor/releases/tag/v0.3.1-multi.1)

**✅ این نسخه روی دو مانیتور واقعی آزمایش شد و در این چیدمان به‌درستی کار کرد.**

**This build was tested on two physical monitors and worked as expected in that setup.**

![DeskAlive Multi-Monitor — انتخاب والپیپر برای نمایشگر اصلی و دوم](https://repository-images.githubusercontent.com/1505713357/1854b54c-2c7d-4010-bb0a-9699aa1fd65b)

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

Rendering and simulated independent display tests passed. Mixed-DPI setups remain unverified. The upstream acceptance script assumes one display. The original documentation describes the upstream release.
