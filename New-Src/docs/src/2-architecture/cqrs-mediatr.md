# الگوی CQRS و MediatR

در **AuroraBase**، تمام درخواست‌های ورودی به سیستم از طریق **MediatR** پردازش می‌شوند. این الگو باعث می‌شود کنترلرها کاملاً سبک (Thin Controllers) باشند و منطق تجاری به صورت ایزوله در Handlerها قرار گیرد.

---

## چرخه کامل یک درخواست (Request Flow)

```mermaid
sequenceDiagram
    participant Client
    participant Controller
    participant MediatR
    participant Pipeline as Pipeline Behaviors
    participant Handler
    participant DB as IApplicationDbContext

    Client->>Controller: HTTP Request
    Controller->>MediatR: Mediator.Send(request)
    MediatR->>Pipeline: Validation / Caching / Logging
    Pipeline->>Handler: Handle(request, ct)
    Handler->>DB: Query / Command
    DB-->>Handler: Result
    Handler-->>Controller: ApiResult<T>
    Controller-->>Client: HTTP Response
```

1. **Controller**: درخواست HTTP را دریافت کرده و بدون منطق اضافه به `Mediator.Send(...)` می‌فرستد.
2. **Pipeline Behaviors**: پیش از رسیدن به Handler، اعتبارسنجی (`FluentValidation`)، لاگینگ و کشینگ (`CachingBehavior`) به صورت خودکار اجرا می‌شوند.
3. **Handler**: منطق اصلی را با `IApplicationDbContext` اجرا کرده و `ApiResult` برمی‌گرداند.

---

## بخش خواندن (Query Side)

در کوئری‌ها هدف **حداکثر سرعت و حداقل مصرف حافظه** است. بنابراین همیشه از `.AsNoTracking()` و `.ProjectToType<TDto>()` (Mapster) استفاده می‌کنیم تا فقط ستون‌های مورد نیاز از دیتابیس خوانده شوند:

```csharp
public sealed record GetUsersQuery : IRequest<ApiResult<List<UserDto>>>;

public sealed class GetUsersHandler(IApplicationDbContext context)
    : IRequestHandler<GetUsersQuery, ApiResult<List<UserDto>>>
{
    public async Task<ApiResult<List<UserDto>>> Handle(GetUsersQuery request, CancellationToken ct)
    {
        var users = await context.Users
            .AsNoTracking()
            .Where(u => u.IsActive)
            .OrderByDescending(u => u.CreatedDate)
            .ProjectToType<UserDto>()
            .ToListAsync(ct);

        return ApiResult<List<UserDto>>.Success(users);
    }
}
```

> 💡 **نکته**: `ProjectToType<UserDto>()` کوئری `SELECT` را در سطح SQL به فیلدهای `UserDto` محدود می‌کند و نیازی به بارگذاری کل جدول نیست.

---

## بخش نوشتن (Command Side)

در دستورات نوشتن (Create / Update / Delete)، از Change Tracker بومی EF Core و `SaveChangesAsync` استفاده می‌کنیم. اعتبارسنجی ورودی نیز توسط `FluentValidation` در پایپ‌لاین انجام می‌شود:

```csharp
public sealed record UpdateUserProfileCommand(Guid UserId, string FullName) : IRequest<ApiResult>;

public sealed class UpdateUserProfileValidator : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpdateUserProfileHandler(IApplicationDbContext context)
    : IRequestHandler<UpdateUserProfileCommand, ApiResult>
{
    public async Task<ApiResult> Handle(UpdateUserProfileCommand request, CancellationToken ct)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, ct);

        if (user is null)
            return ApiResult.NotFound("کاربر یافت نشد.");

        user.FullName = request.FullName;
        await context.SaveChangesAsync(ct);

        return ApiResult.Success();
    }
}
```
