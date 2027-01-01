# میدل‌ویر بلک‌لیست توکن

از آنجا که JWT به صورت ذاتی **Stateless** است، پس از صدور تا زمان انقضا معتبر باقی می‌ماند. برای پشتیبانی از **Logout فوری** و **ابطال نشست (Session Revocation)**، از مکانیزم بلک‌لیست کم‌تأخیر استفاده می‌کنیم.

---

## پیاده‌سازی `TokenManager`

هنگامی که کاربر خارج می‌شود یا نشست او توسط ادمین مسدود می‌گردد، `TokenManager` شناسه یکتای توکن (`Jti`) را با زمان انقضای باقی‌مانده (Remaining TTL) در `ICacheService` ذخیره می‌کند:

```csharp
public async Task DeactivateAsync(string jti, DateTime expiresAt, CancellationToken ct = default)
{
    var remainingTime = expiresAt - DateTime.UtcNow;
    if (remainingTime <= TimeSpan.Zero)
        return;

    await cacheService.SetAsync(
        $"jwt:blocklist:{jti}",
        true,
        remainingTime,
        ct);
}
```

---

## جایگاه حیاتی `JwtBlocklistMiddleware` در پایپ‌لاین

ترتیب قرارگیری این Middleware در `Program.cs` اهمیت امنیتی بالایی دارد:

```csharp
app.UseAuthentication();          // ۱. احراز هویت و خواندن Claims (از جمله Jti)
app.UseMiddleware<JwtBlocklistMiddleware>(); // ۲. بررسی بلک‌لیست پیش از مجوزدهی
app.UseAuthorization();           // ۳. بررسی دسترسی‌ها (RBAC)
```

### چرا بین `UseAuthentication` و `UseAuthorization`؟

- **پس از `UseAuthentication`**: تا `HttpContext.User` و Claim `jti` از توکن استخراج شده باشد.
- **پیش از `UseAuthorization`**: تا درخواست‌های دارای توکن باطل‌شده **حتی به مرحله بررسی Policy و RBAC نرسند** و بلافاصله با `401 Unauthorized` مسدود شوند.

> 💡 **نکته**: به دلیل استفاده از `Aurora.Cache` (HybridCache)، بررسی بلک‌لیست در حافظه L1 با تأخیری در حد نانوثانیه انجام می‌شود و عملاً سرباری روی کارایی API ندارد.
