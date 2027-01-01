# چرخه حیات JWT و رفرش توکن

ماژول **`Aurora.Jwt`** مسئولیت تولید، امضای دیجیتال، اعتبارسنجی و چرخش امن توکن‌ها را در **AuroraBase** بر عهده دارد.

---

## ساختار Access Token

هر Access Token شامل Claimهای استاندارد و اختصاصی زیر است:
- `sub` / `NameIdentifier`: شناسه یکتای کاربر (`UserId`)
- `role`: نقش‌های کاربر
- `jti` (**JWT ID**): شناسه یکتای توکن (GUID) که برای ابطال فوری در **Token Blacklist** استفاده می‌شود.

---

## امنیت رمزنگاری در `JwtService`

1. **الزام حداقل طول کلید ۲۵۶ بیتی (256-bit Key Enforcement)**:
   - در زمان راه‌اندازی و تولید توکن، `JwtService` طول کلید امضا (`SecretKey`) را بررسی می‌کند. اگر کلید کمتر از ۳۲ بایت (۲۵۶ بیت) باشد، از اجرای ناامن جلوگیری کرده و خطا پرتاب می‌کند.
2. **تولید Refresh Token با `RandomNumberGenerator`**:
   - برای تولید Refresh Token از `Guid.NewGuid()` استفاده **نمی‌شود** (زیرا قابل پیش‌بینی است). به جای آن از `RandomNumberGenerator.GetBytes(32)` و تبدیل به Base64 استفاده می‌شود:

```csharp
public static string GenerateRefreshToken()
{
    var randomBytes = RandomNumberGenerator.GetBytes(32);
    return Convert.ToBase64String(randomBytes);
}
```

---

## چرخه چرخش Refresh Token (Token Rotation)

برای جلوگیری از سوءاستفاده از توکن‌های دزدیده‌شده و پیشگیری از **Race Condition** در درخواست‌های همزمان:

1. کلاینت `RefreshToken` را ارسال می‌کند.
2. سیستم نشست (`Session`) متناظر را در دیتابیس پیدا کرده و بررسی می‌کند که:
   - منقضی نشده باشد.
   - قبلاً باطل (`Revoked`) نشده باشد.
3. در یک تراکنش، `RefreshToken` فعلی **باطل** شده و یک جفت `AccessToken` و `RefreshToken` جدید صادر و ذخیره می‌شود.

> ⚠️ **هشدار**: اگر یک Refresh Token که قبلاً استفاده و باطل شده مجدداً ارسال شود، نشانه سرقت توکن است و می‌توان کل نشست‌های کاربر را ابطال کرد.
