# DeskAlive Multi-Monitor · Unofficial build

## سازندهٔ اصلی DeskAlive · Original creator

**[سجاد پروانه · Sajad Parvaneh (@sajadp)](https://github.com/sajadp)**

این نسخه یک فورک غیررسمی از **[مخزن اصلی DeskAlive](https://github.com/sajadp/deskalive)** است. در این فورک، امکان انتخاب والپیپر جداگانه برای هر مانیتور و نمایش یک والپیپر پیوسته روی دو مانیتور اضافه شده است.

This unofficial fork of **[sajadp/deskalive](https://github.com/sajadp/deskalive)** adds independent wallpapers for two monitors and a shared panoramic mode.

## [دانلود مستقیم نسخهٔ ویندوز | Download Windows x64 EXE](https://github.com/bootramp/deskalive-multi-monitor/releases/download/v0.3.1-multi.3/DeskAlive-Multi.3.exe)

**DeskAlive-Multi.3.exe** · 23.3 MB · [v0.3.1-multi.3](https://github.com/bootramp/deskalive-multi-monitor/releases/tag/v0.3.1-multi.3)

**شهاب** — در بخش «شخصیت‌ها» شهاب را انتخاب کنید. چشم‌هایش نشانگر را دنبال می‌کنند، سرش نرم می‌چرخد و وقتی مکث کنید لبخند می‌زند.

**Shahab** — Select Shahab in Characters. His glowing eyes follow the pointer, his head turns smoothly and he smiles when you pause.

![Shahab](Shahab.png)

**فقط یک نمایشگر** — «نمایشگر اصلی» یا «نمایشگر دوم» را انتخاب کنید و «فقط همین نمایشگر» را روشن کنید. برای بازگشت به دو تصویر مستقل آن را خاموش کنید. «پیوسته» یک تصویر روی هر دو نمایشگر می‌کشد.

**پشمک** — از بخش «شخصیت‌ها» گربه را انتخاب کنید. سر و چشم‌هایش با حرکت ماوس می‌چرخند.

**بتمن** — برای یک تصویر ثابت از گاتهام در شب، «بتمن» را انتخاب کنید. Select Batman for a static Gotham night scene.

![Batman](Batman.png)

![پشمک و انتخاب نمایشگر در DeskAlive](Pashmak.png)

**Only this display** — Select Primary or Secondary, then toggle Only this display. Toggle it off for two independent scenes or select Span for one continuous wallpaper.

**Pashmak** — Open Characters and pick Pashmak. The kitten tilts its head, follows the pointer with its eyes and blinks.

نسخهٔ multi.1 روی دو نمایشگر واقعی با موفقیت آزمایش شد. قابلیت‌های جدید multi.2 و multi.3 با تست نرم‌افزاری بررسی شده‌اند.

The previous multi.1 build worked on two physical monitors. The new multi.2 and multi.3 features have been tested in software only.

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

The build produces DeskAlive.exe. The separately packaged executable is named DeskAlive-Multi.3.exe. The original update checker points to upstream releases, which may omit these changes.

Rendering and simulated independent display tests passed. Mixed-DPI setups remain unverified. The upstream acceptance script assumes one display. The original documentation describes the upstream release.



