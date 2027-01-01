# فلو ورود با OTP

احراز هویت مبتنی بر **OTP (One-Time Password)** در **AuroraBase** جایگزین امنی برای ورود با رمز عبور ثابت است که هم تجربه کاربری ساده‌تری دارد و هم ریسک سرقت رمز عبور را از بین می‌برد.

---

## چرخه کامل احراز هویت با OTP

```mermaid
sequenceDiagram
    participant Client
    participant API as Auth Controller
    participant Cache as Aurora.Cache (Redis/Memory)
    participant SMS as SMS Provider
    participant DB as IApplicationDbContext
    participant JWT as Aurora.Jwt

    Client->>API: POST /auth/request-otp (PhoneNumber + Captcha)
    API->>Cache: بررسی Rate Limit و وجود OTP فعال
    API->>Cache: ذخیره کد OTP + شمارنده تلاش (TTL: 2 min)
    API->>SMS: ارسال پیامک کد تایید
    API-->>Client: 200 OK (کد ارسال شد)

    Client->>API: POST /auth/verify-otp (PhoneNumber + Code)
    API->>Cache: دریافت کد و بررسی تعداد تلاش‌ها
    alt کد نامعتبر یا منقضی شده
        API->>Cache: افزایش شمارنده تلاش ناموفق
        API-->>Client: 400 Bad Request
    else کد معتبر
        API->>Cache: حذف فوری OTP (یکبار مصرف)
        API->>DB: واکشی کاربر یا ثبت‌نام خودکار
        API->>JWT: تولید AccessToken + RefreshToken
        API-->>Client: 200 OK (Tokens)
    end
```

---

## محافظت در برابر حملات Brute-Force و Rate Limiting

1. **محدودیت نرخ ارسال (Rate Limiting)**:
   - پیش از ارسال کد جدید، سیستم بررسی می‌کند که آیا برای شماره موبایل مورد نظر هنوز کد فعالی در `Aurora.Cache` وجود دارد یا خیر؛ در غیر این صورت از ارسال مجدد پیامک جلوگیری می‌شود.
2. **محدودیت تعداد تلاش (Attempt Limit)**:
   - در هنگام تایید کد، تعداد دفعات خطا در کش ثبت می‌شود. پس از رسیدن به حد مجاز (مثلاً ۵ تلاش ناموفق)، کد OTP فوراً باطل شده و کاربر باید درخواست جدید ثبت کند.
3. **زمان انقضای کوتاه (Short TTL)**:
   - کدهای OTP معمولاً دارای عمر **۲ دقیقه** هستند و بلافاصله پس از اولین استفاده موفق از کش حذف می‌شوند.

> 💡 **نکته**: در صورت فعال بودن کپچا، درخواست اولیه OTP حتماً باید همراه با `CaptchaId` و پاسخ معتبر از ماژول `Aurora.Captcha` ارسال شود.
