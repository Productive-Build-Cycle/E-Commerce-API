# Aurora.Logger و ردیابی لاگ

ماژول **`Aurora.Logger`** بر پایه **Serilog** و `LogContext` طراحی شده است تا لاگ‌های ساختاریافته (Structured Logs) را با جزئیات دقیق فراخواننده و بدون افشای اطلاعات حساس ثبت کند.

---

## ردیابی خودکار فراخواننده (Caller Tracking)

در متدهای `IAuroraLogger` و پیاده‌سازی `AuroraLogger`، از Attributeهای کامپایلر C# استفاده شده است تا بدون هیچ سربار Runtime (مانند خواندن `StackTrace`)، فایل، شماره خط و نام متد فراخواننده ثبت شوند:

```csharp
public interface IAuroraLogger
{
    void LogInformation(
        string message,
        object? data = null,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0,
        [CallerMemberName] string memberName = "");
}
```

> 💡 **نکته**: این مقادیر در زمان کامپایل (Compile-Time) تزریق می‌شوند و هیچ هزینه کارایی در زمان اجرا ندارند.

---

## سانسور خودکار اطلاعات حساس (Credential Redaction)

برای جلوگیری از ثبت تصادفی اطلاعات محرمانه در فایل‌های لاگ یا Seq/Elasticsearch، ماژول `Aurora.Logger` پیش از سریالایز کردن داده‌ها، کلیدهای حساس زیر را به صورت خودکار با `***REDACTED***` جایگزین می‌کند:

- `Password`
- `Token` / `AccessToken` / `RefreshToken`
- `Otp`
- `Secret` / `SecretKey`

> ⚠️ **هشدار**: همیشه به جای الحاق رشته‌ها (`$"User {password}"`)، داده‌ها را به صورت پارامتر ساختاریافته به لاگر بدهید تا مکانیزم Redaction بتواند فیلدهای حساس را شناسایی و سانسور کند.
