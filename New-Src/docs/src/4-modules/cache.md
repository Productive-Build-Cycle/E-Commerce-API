# Aurora.Cache و HybridCache

ماژول **`Aurora.Cache`** بر پایه **`HybridCache`** در .NET 9+ ساخته شده است و یک لایه کشینگ دو سطحی (**L1 + L2**) را به صورت یکپارچه ارائه می‌دهد.

---

## معماری دو سطحی (L1 + L2)

```mermaid
flowchart LR
    App[Application] --> HC[HybridCache]
    HC --> L1[L1: In-Memory Cache<br/>سرعت نانوثانیه]
    L1 -.->|Cache Miss| L2[L2: Redis Distributed Cache<br/>اشتراک‌گذاری بین نودها]
    L2 -.->|Cache Miss| DB[(Database)]
```

- **L1 (In-Memory)**: داده‌های پرمصرف در حافظه محلی سرور نگهداری می‌شوند تا بدون هیچ تأخیر شبکه خوانده شوند.
- **L2 (Redis)**: برای همگام‌سازی بین چندین اینستنس (Scale-out) و ماندگاری کش پس از ری‌استارت سرویس.

---

## جلوگیری از Cache Stampede (Dogpiling Prevention)

در APIهای پرترافیک، اگر یک کلید کش منقضی شود و همزمان ۱۰۰۰ درخواست به آن کلید برسند، در روش‌های سنتی هر ۱۰۰۰ درخواست به دیتابیس هجوم می‌برند (**Cache Stampede**).

`HybridCache` در `Aurora.Cache` این مشکل را به صورت بومی حل می‌کند:
- فقط **اولین درخواست** اجازه اجرای Factory (کوئری دیتابیس) را دارد.
- ۹۹۹ درخواست همزمان دیگر منتظر نتیجه همان درخواست اول می‌مانند و سپس همه پاسخ کش‌شده را دریافت می‌کنند.

---

## حذف گروهی مبتنی بر تگ (Tag-Based Eviction)

در نسخه‌های قدیمی، برای حذف گروهی کش‌ها مجبور به نگهداری یک لیست سنگین از کلیدها (مانند `sys:key_registry`) بودیم. در `Aurora.Cache` با استفاده از **`ExtractTags`** و **`RemoveByTagAsync`**، مدیریت تگ‌ها به صورت بومی و بسیار سبک انجام می‌شود:

```csharp
var settings = await cacheService.GetOrCreateAsync(
    "settings:general",
    async ct => await context.Settings.GetByGroupAsync("General", ct),
    tags: ["settings", "group:general"],
    cancellationToken: ct);

// حذف تمام کش‌های مرتبط با تنظیمات بدون نیاز به دانستن کلیدها:
await cacheService.RemoveByTagAsync("settings", ct);
```
