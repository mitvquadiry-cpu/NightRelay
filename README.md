# Night Relay | ایستگاه خاموش

دموی مستقل ترس و بقا برای گوشی اندروید ۶ یا بالاتر با پردازندهٔ ۶۴ بیتی ARM. منو و پیام‌های داخل بازی انگلیسی‌اند. پروژه از مدل، صدا یا نقشهٔ Resident Evil استفاده نمی‌کند.

## ساخت با GitHub Actions
1. فایل ZIP را باز کنید. **محتویات** پوشهٔ NightRelay را در ریشهٔ مخزن بگذارید، نه خود پوشه را. پوشهٔ مخفی `.github` هم باید منتقل شود.
2. در Settings → Secrets and variables → Actions مقادیر `UNITY_LICENSE` (محتوای لایسنس معتبر مطابق روش فعال‌سازی GameCI)، `UNITY_EMAIL` و `UNITY_PASSWORD` را تنظیم کنید. راهنما: https://game.ci/docs/github/activation/ . لایسنس و رمز را هرگز در فایل پروژه یا چت قرار ندهید. روش فعال‌سازی به نوع لایسنس بستگی دارد.
3. Actions → Build Android APK → Run workflow. پس از موفقیت، آرتیفکت NightRelay-Android را دانلود و از ZIP خارج کنید. NightRelay.apk برای تست مستقیم است، نه انتشار در Play Store.

## اجرا در ویرایشگر
با Unity Hub نسخهٔ 2022.3.62f1 را همراه Android Build Support، SDK/NDK و OpenJDK نصب کنید. پروژه را باز و Play را بزنید؛ صحنه در زمان اجرا ساخته می‌شود. برای APK محلی ابتدا از Build Settings به Android سوییچ کنید، سپس Night Relay → Build Android APK را بزنید. خروجی در `build/Android/NightRelay.apk` است.

## کنترل
LEFT/RIGHT یا A/D چرخیدن؛ FWD/BACK یا W/S حرکت در جهت بدن. USE یا E نزدیک در، میز و دستگاه. FIRE یا Space رو به دشمن. HEAL یا H برای استفاده از پانسمان. LOG یا Tab برای توقف و دیدن هدف؛ با RESUME ادامه دهید.

## راه‌حل معما (اسپویل)
فیوز روی میز اتاق Dispatch را بردارید. از در غربی به Generator بروید و کنار دستگاه از فیوز استفاده کنید. از Dispatch وارد در شرقی شوید و کارت را از کمد وسط Records بردارید. به دریچهٔ جنوبی Dispatch برگردید. جعبهٔ کوچک Generator مهمات و یک پانسمان دارد. فرار از دشمن هم ممکن است.
