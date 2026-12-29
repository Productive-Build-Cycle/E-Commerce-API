# موتور صفحه‌بندی دوگانه

**AuroraBase** برای پوشش دادن تمام سناریوهای نمایش لیست، دو مکانیزم صفحه‌بندی استاندارد را به صورت همزمان ارائه می‌دهد:

1. **Offset-Based Pagination** (`ApplyPageBasedPaginationAsync`)
2. **Cursor / Keyset-Based Pagination** (`ApplyCursorBasedPaginationAsync`)

---

## ۱. صفحه‌بندی مبتنی بر صفحه (Offset-Based)

این روش از دستورات `OFFSET` و `FETCH NEXT` در SQL استفاده می‌کند و برای **پنل‌های ادمین** و **جداول مدیریتی** که کاربر نیاز به پرش به صفحه خاص (مثلاً صفحه ۵) و دانستن تعداد کل صفحات (`TotalCount`) دارد، ایده‌آل است.

```csharp
var result = await context.Users
    .AsNoTracking()
    .OrderByDescending(u => u.CreatedDate)
    .ProjectToType<UserDto>()
    .ApplyPageBasedPaginationAsync(request.PageNumber, request.PageSize, ct);
```

> ⚠️ **هشدار**: در جداول بسیار بزرگ (میلیونی)، `OFFSET`های بزرگ باعث اسکن و دور ریختن ردیف‌های قبلی در دیتابیس شده و کند می‌شوند. در این موارد از روش دوم استفاده کنید.

---

## ۲. صفحه‌بندی مبتنی بر اشاره‌گر (Cursor / Keyset-Based)

در لیست‌های حجیم، فیدهای خبری و **اسکرول بی‌نهایت (Infinite Scroll)**، صفحه‌بندی Offset-Based دو مشکل اساسی دارد:
- **تکرار یا جا افتادن رکوردها (Duplicate/Skipped Rows)** هنگام درج رکورد جدید در حین اسکرول.
- **افت کارایی** در صفحات عمیق.

روش **Keyset / Cursor-Based** با استفاده از شرط `WHERE Id > @LastId` (روی ستون ایندکس‌شده) مستقیماً به نقطه مورد نظر پرش می‌کند و کارایی **$O(1)$** در دیتابیس دارد:

```csharp
var result = await context.Logs
    .AsNoTracking()
    .OrderBy(l => l.Id)
    .ProjectToType<LogDto>()
    .ApplyCursorBasedPaginationAsync(request.Cursor, request.PageSize, ct);
```

---

## مقایسه سریع

| ویژگی | Offset-Based (`PageNumber`) | Cursor-Based (`Cursor`) |
| :--- | :--- | :--- |
| **کاربرد اصلی** | جداول مدیریتی و پنل ادمین | اسکرول بی‌نهایت و داده‌های حجیم |
| **پرش به صفحه دلخواه** | بله | خیر (فقط بعدی / قبلی) |
| **کارایی در صفحات عمیق** | کاهش می‌یابد ($O(N)$) | ثابت و بسیار سریع ($O(1)$) |
| **پایداری هنگام درج داده جدید** | احتمال تکرار/جاافتادن ردیف | کاملاً پایدار |
