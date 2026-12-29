# چک‌لیست پروداکشن

پیش از انتشار سرویس **AuroraBase** در محیط عملیاتی (Production)، تمام موارد زیر را بررسی و تایید کنید:

---

## ۱. امنیت (Security)

- [ ] **کلید امضای JWT**: کلید `JwtSettings:SecretKey` حداقل **۳۲ کاراکتر (۲۵۶ بیت)** و به صورت تصادفی و امن تولید شده باشد (از کلیدهای نمونه استفاده نکنید).
- [ ] **عدم افشای داده‌های حساس**: `EnableSensitiveDataLogging()` در EF Core غیرفعال باشد و `ASPNETCORE_ENVIRONMENT` روی `Production` تنظیم شود.
- [ ] **HTTPS و HSTS**: گواهی SSL معتبر نصب شده و `UseHsts()` و `UseHttpsRedirection()` فعال باشند.
- [ ] **CORS**: دامنه‌های مجاز (`AllowedOrigins`) به جای `*` به دامنه‌های دقیق فرانت‌اند محدود شوند.

---

## ۲. دیتابیس (Database)

- [ ] **مایگریشن در CI/CD**: اعمال مایگریشن‌ها به صورت خودکار در پایپ‌لاین استقرار یا پیش از بالا آمدن سرویس انجام شود.
- [ ] **Connection Pooling**: تنظیمات `Max Pool Size` در Connection String متناسب با ترافیک سرویس بررسی شود.
- [ ] **ایندکس‌های یکتا (Filtered Unique Indexes)**: ایندکس‌های یکتا روی فیلدهای کلیدی (مانند شماره موبایل یا نام کاربری فعال) ایجاد شده باشند.

---

## ۳. کشینگ و کارایی (Caching & Performance)

- [ ] **اتصال Redis برای L2**: برای محیط‌های چند نودی (Scale-out)، Connection String ردیس در `Aurora.Cache` تنظیم شود تا `HybridCache` لایه L2 را فعال کند.

---

## ۴. لاگینگ و مانیتورینگ (Logging)

- [ ] **تنظیمات Serilog**: خروجی‌های لاگ (Console / File / Seq) پیکربندی شده باشند.
- [ ] **سیاست چرخش فایل (Rolling Policy)**: برای لاگ‌های فایلی، `rollingInterval` و `retainedFileCountLimit` تنظیم شود تا دیسک سرور پر نشود.

> ⚠️ **هشدار**: هرگز فایل‌های `appsettings.Production.json` حاوی رمزهای عبور واقعی را در مخزن Git کامیت نکنید؛ از **Environment Variables** یا **Secret Manager** استفاده کنید.
