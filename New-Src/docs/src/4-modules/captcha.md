# Aurora.Captcha و ImageSharp

ماژول **`Aurora.Captcha`** مسئول تولید تصاویر کپچای امن، سریع و سازگار با تمام سیستم‌عامل‌ها (Windows و Linux Docker) با استفاده از کتابخانه **SixLabors.ImageSharp** است.

---

## ایمنی در چندنخی (Thread-Safety) با `Random.Shared`

در برنامه‌های وب که همزمان صدها درخواست تولید کپچا دریافت می‌کنند، استفاده از یک نمونه `new Random()` مشترک باعث خرابی وضعیت داخلی (State Corruption) و تولید اعداد تکراری یا صفر می‌شود.

در `Aurora.Captcha` از **`Random.Shared`** (.NET 6+) استفاده شده که کاملاً **Thread-Safe** و بدون نیاز به `lock` است:

```csharp
var code = Random.Shared.Next(10000, 99999).ToString();
```

---

## مدیریت بهینه حافظه و Streamها

در تولید تصاویر، تخصیص بی‌رویه آرایه‌های بایت می‌تواند باعث فشار به Garbage Collector (LOH) شود. در `Aurora.Captcha`:
- تمام اشیاء `Image` و `MemoryStream` با `using` بلافاصله آزاد می‌شوند.
- تصویر خروجی به صورت `byte[]` یا Base64 به همراه `CaptchaId` برگردانده می‌شود و کد صحیح با زمان انقضای کوتاه در `Aurora.Cache` ذخیره می‌گردد.
