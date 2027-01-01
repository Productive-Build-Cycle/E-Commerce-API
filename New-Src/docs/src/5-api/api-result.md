# ساختار ApiResult و کدهای وضعیت

تمام پاسخ‌های API در **AuroraBase** از یک قرارداد واحد به نام **`ApiResult`** و **`ApiResult<T>`** پیروی می‌کنند تا کلاینت‌ها (Frontend / Mobile) همیشه با یک ساختار JSON قابل پیش‌بینی کار کنند.

---

## ساختار `ApiResult<T>`

```csharp
public class ApiResult<T>
{
    public bool IsSuccess { get; init; }
    public string? Message { get; init; }
    public T? Data { get; init; }
    public int Code { get; init; }
    public Dictionary<string, string[]>? ValidationErrors { get; init; }
}
```

### نمونه خروجی موفق و ناموفق

```json
// پاسخ موفق (200 OK)
{
  "isSuccess": true,
  "message": "عملیات با موفقیت انجام شد.",
  "data": { "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6", "title": "محصول نمونه" },
  "code": 200,
  "validationErrors": null
}
```

---

## نگاشت هوشمند کدهای وضعیت در `BaseController.Sender`

در بسیاری از پروژه‌ها، کنترلرها به اشتباه برای همه خطاها `400 Bad Request` برمی‌گردانند. در `BaseController.Sender`، کد وضعیت HTTP به صورت هوشمند بر اساس `ApiResult.Code` نگاشت می‌شود:

- `200` ← `Ok(result)`
- `201` ← `Created(..., result)`
- `400` ← `BadRequest(result)`
- `401` ← `Unauthorized(result)`
- `403` ← `StatusCode(403, result)`
- `404` ← `NotFound(result)`

```csharp
protected async Task<IActionResult> Sender<T>(IRequest<ApiResult<T>> request, CancellationToken ct = default)
{
    var result = await Mediator.Send(request, ct);
    return result.Code switch
    {
        200 => Ok(result),
        201 => StatusCode(StatusCodes.Status201Created, result),
        401 => Unauthorized(result),
        403 => StatusCode(StatusCodes.Status403Forbidden, result),
        404 => NotFound(result),
        _ => BadRequest(result)
    };
}
```

> 💡 **نکته**: این رویکرد باعث می‌شود تیم فرانت‌اند بتواند با یک Interceptor ساده روی `response.status` و `isSuccess`، تمام خطاها، پیام‌ها و خطاهای اعتبارسنجی فرم‌ها (`validationErrors`) را به صورت یکپارچه مدیریت کند.
