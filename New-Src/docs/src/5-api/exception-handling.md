# مدیریت سراسری خطاها

در **AuroraBase**، مدیریت استثناها به صورت متمرکز از طریق **`UseExceptionHandler`** و کلاس **`ExceptionHandler`** انجام می‌شود؛ بنابراین نیازی به نوشتن `try/catch` در کنترلرها یا Handlerها نیست.

---

## سریالایزیشن خالص با `System.Text.Json`

در بازنگری معماری، کتابخانه قدیمی `Newtonsoft.Json` به طور کامل از پروژه حذف شده و تمام خروجی‌های خطا با **`System.Text.Json`** سریالایز می‌شوند که مصرف حافظه کمتر و سرعت بالاتری دارد.

---

## تفکیک محیط توسعه و پروداکشن

- **در محیط `Development`**: جزئیات خطا برای دیباگ سریع‌تر قابل مشاهده است.
- **در محیط `Production`**:
  - متن کامل استثنا و `StackTrace` به صورت ساختاریافته در **`Aurora.Logger`** (Serilog) ثبت می‌شود.
  - به کلاینت فقط یک پیام عمومی و امن (بدون افشای ساختار داخلی دیتابیس یا مسیر فایل‌ها) در قالب `ApiResult` با کد `500` برگردانده می‌شود.

```csharp
logger.LogError("Unhandled exception occurred", new { exception.Message, TraceId = context.TraceIdentifier });

context.Response.StatusCode = StatusCodes.Status500InternalServerError;
context.Response.ContentType = "application/json";

var response = ApiResult.Failure("خطای داخلی سرور رخ داده است.", 500);
await context.Response.WriteAsJsonAsync(response, ct);
```

> ⚠️ **هشدار**: هرگز `StackTrace` یا `InnerException.Message` را در محیط پروداکشن به کلاینت برنگردانید، زیرا می‌تواند اطلاعات حساسی درباره ساختار کد و دیتابیس فاش کند.
