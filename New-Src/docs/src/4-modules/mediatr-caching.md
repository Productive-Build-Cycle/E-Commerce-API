# کشینگ خودکار در MediatR

برای حذف کامل کدهای تکراری کشینگ از داخل Query Handlerها، **AuroraBase** از یک **MediatR Pipeline Behavior** به نام `CachingBehavior<TRequest, TResponse>` و اینترفیس نشانگر `ICacheableQuery` استفاده می‌کند.

---

## نحوه عملکرد `CachingBehavior`

1. هر درخواست (`IRequest`) پیش از رسیدن به Handler از `CachingBehavior` عبور می‌کند.
2. اگر درخواست `ICacheableQuery` را پیاده‌سازی **نکرده باشد**، مستقیماً به Handler می‌رود.
3. اگر `ICacheableQuery` را پیاده‌سازی **کرده باشد**:
   - ابتدا `CacheKey` در `Aurora.Cache` بررسی می‌شود.
   - در صورت وجود (**Cache Hit**)، پاسخ بلافاصله بدون اجرای Handler یا کوئری دیتابیس برگردانده می‌شود.
   - در صورت نبود (**Cache Miss**)، Handler اجرا شده و نتیجه با `Expiration` و `Tags` مشخص‌شده در کش ذخیره می‌گردد.

---

## مقایسه Query کش‌شده در برابر Query عادی

```csharp
// ۱. Query عادی (بدون کش)
public sealed record GetUserProfileQuery(Guid UserId) : IRequest<ApiResult<UserDto>>;

// ۲. Query کش‌شده (Zero-Boilerplate)
public sealed record GetPublicMenusQuery : IRequest<ApiResult<List<MenuDto>>>, ICacheableQuery
{
    public string CacheKey => "menus:public";
    public TimeSpan? Expiration => TimeSpan.FromHours(1);
    public string[]? Tags => ["menus"];
}
```

> 💡 **نکته**: برای دستورات نوشتن (Commands) که داده‌های کش‌شده را تغییر می‌دهند، می‌توانید در انتهای Command Handler متد `RemoveByTagAsync("menus")` را فراخوانی کنید تا کش به صورت خودکار به‌روز شود.
