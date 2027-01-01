# انتزاع با IApplicationDbContext

در معماری تمیز (**Clean Architecture**)، لایه `Application` نباید به جزئیات پیاده‌سازی دیتابیس در `Infrastructure` وابسته باشد. در **AuroraBase**، این اصل (**Dependency Inversion Principle**) از طریق اینترفیس `IApplicationDbContext` در مسیر `Application/Common/Interfaces/IApplicationDbContext.cs` پیاده‌سازی شده است.

---

## چرا `Microsoft.EntityFrameworkCore` در لایه Application استاندارد است؟

بسیاری به اشتباه تصور می‌کنند وجود `DbSet<T>` در `Application` نقض Clean Architecture است. در واقع:
- `Microsoft.EntityFrameworkCore` یک **انتزاع (Abstraction)** است، نه درایور دیتابیس (مانند `SqlServer` یا `Npgsql`).
- خودِ `ApplicationDbContext` و تنظیمات اتصال، Interceptorها و مایگریشن‌ها در لایه `Infrastructure` باقی می‌مانند.
- در تست‌های واحد می‌توان `IApplicationDbContext` را با EF Core InMemory یا SQLite جایگزین کرد.

---

## ساختار کامل `IApplicationDbContext` (۱۲ DbSet)

این اینترفیس شامل **۱۲ `DbSet`** دسته‌بندی‌شده به همراه متدهای ذخیره و تراکنش است:

```csharp
public interface IApplicationDbContext
{
    // Auth (7 DbSets)
    DbSet<User> Users { get; }
    DbSet<Session> Sessions { get; }
    DbSet<Role> Roles { get; }
    DbSet<RoleClaim> RoleClaims { get; }
    DbSet<Menu> Menus { get; }
    DbSet<UserClaim> UserClaims { get; }
    DbSet<Service> Services { get; }

    // Junction Tables (4 DbSets)
    DbSet<UserRole> UserRoles { get; }
    DbSet<RoleMenu> RoleMenus { get; }
    DbSet<RoleService> RoleServices { get; }
    DbSet<MenuService> MenuServices { get; }

    // Base (1 DbSet)
    DbSet<Setting> Settings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
```

---

## مدیریت تراکنش‌های اتمیک با `BeginTransactionAsync`

برای عملیات چندمرحله‌ای یا بالک (مانند همگام‌سازی نقش‌ها و دسترسی‌های یک کاربر) که باید به صورت **اتمیک (All-or-Nothing)** انجام شوند، از `BeginTransactionAsync` استفاده می‌کنیم:

```csharp
public sealed class SyncRolePermissionsHandler(IApplicationDbContext context)
    : IRequestHandler<SyncRolePermissionsCommand, ApiResult>
{
    public async Task<ApiResult> Handle(SyncRolePermissionsCommand request, CancellationToken ct)
    {
        await using var transaction = await context.BeginTransactionAsync(ct);

        try
        {
            // ۱. حذف دسترسی‌های قبلی نقش
            await context.RoleClaims
                .Where(rc => rc.RoleId == request.RoleId)
                .ExecuteDeleteAsync(ct);

            // ۲. درج دسترسی‌های جدید
            var newClaims = request.Permissions.Select(p => new RoleClaim
            {
                RoleId = request.RoleId,
                ClaimType = "Permission",
                ClaimValue = p
            });

            context.RoleClaims.AddRange(newClaims);
            await context.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);
            return ApiResult.Success();
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}
```

> 💡 **نکته**: استفاده از `await using var transaction` تضمین می‌کند در صورت بروز خطای غیرمنتظره قبل از `CommitAsync`، تراکنش به صورت خودکار Rollback و Dispose شود.
