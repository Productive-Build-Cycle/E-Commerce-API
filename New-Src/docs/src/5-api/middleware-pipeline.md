# پایپ‌لاین Middlewareها

ترتیب اجرای Middlewareها در `Program.cs` تعیین‌کننده امنیت، کارایی و نحوه مدیریت خطاها در **AuroraBase** است. هر درخواست HTTP به ترتیب از بالا به پایین وارد پایپ‌لاین شده و پاسخ در مسیر برگشت از پایین به بالا عبور می‌کند.

---

## نمودار جریان پایپ‌لاین

```mermaid
flowchart TD
    Req([HTTP Request]) --> EH[1. ExceptionHandler]
    EH --> HSTS[2. HSTS / HttpsRedirection]
    HSTS --> SW[3. Swagger UI - Dev Only]
    SW --> CORS[4. CORS]
    CORS --> AUTH[5. UseAuthentication]
    AUTH --> BL[6. UseJwtBlocklist]
    BL --> AUTHZ[7. UseAuthorization]
    AUTHZ --> CTRL[8. MapControllers]
    CTRL --> Res([HTTP Response])
```

---

## ترتیب استاندارد در `Program.cs`

1. **`UseExceptionHandler`**: باید اولین Middleware باشد تا تمام خطاهای لایه‌های بعدی را دریافت و مدیریت کند.
2. **`UseHsts` و `UseHttpsRedirection`**: اجبار ارتباط امن HTTPS در محیط پروداکشن.
3. **`UseSwagger` / `UseSwaggerUI`**: فعال فقط در محیط `Development`.
4. **`UseCors`**: اعمال سیاست‌های دسترسی مبدا پیش از احراز هویت.
5. **`UseAuthentication`**: اعتبارسنجی توکن JWT و پر کردن `HttpContext.User`.
6. **`UseJwtBlocklist`**: بررسی بلک‌لیست توکن (`Jti`) در کش.
7. **`UseAuthorization`**: بررسی نقش‌ها و دسترسی‌های RBAC.
8. **`MapControllers`**: مسیریابی به اکشن کنترلر.

> ⚠️ **هشدار**: `UseJwtBlocklist` حتماً باید **پس از `UseAuthentication`** (تا `Jti` از توکن خوانده شده باشد) و **پیش از `UseAuthorization`** قرار گیرد تا توکن‌های باطل‌شده حتی به مرحله بررسی دسترسی‌ها نرسند و فوراً `401 Unauthorized` دریافت کنند.
