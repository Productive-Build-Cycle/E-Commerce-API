# دسترسی‌ها و RBAC

کنترل دسترسی در **AuroraBase** بر پایه مدل **RBAC (Role-Based Access Control)** و **Permission-Based** طراحی شده است تا دسترسی کاربران به Endpointها و منوها با دقت بالا و بدون نیاز به کوئری‌های سنگین دیتابیس در هر درخواست کنترل شود.

---

## معماری `IPermissionService` و کشینگ دسترسی‌ها

به جای Join زدن جداول `Users`، `UserRoles`، `Roles` و `RoleClaims` در هر درخواست HTTP، سرویس `IPermissionService` دسترسی‌های هر نقش را در کش نگهداری می‌کند:

- **کلید کش**: `auth:role:{roleId}:perms`
- **ساختار داده**: `HashSet<string>(StringComparer.OrdinalIgnoreCase)` برای جستجوی **$O(1)$** و عدم حساسیت به بزرگی و کوچکی حروف.

```csharp
public async Task<bool> HasPermissionAsync(Guid roleId, string permission, CancellationToken ct = default)
{
    var permissions = await cacheService.GetOrCreateAsync(
        $"auth:role:{roleId}:perms",
        async token =>
        {
            var list = await context.RoleClaims
                .AsNoTracking()
                .Where(rc => rc.RoleId == roleId && rc.ClaimType == "Permission")
                .Select(rc => rc.ClaimValue)
                .ToListAsync(token);

            return new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
        },
        tags: [$"role:{roleId}"],
        cancellationToken: ct);

    return permissions.Contains(permission);
}
```

---

## همگام‌سازی اتمیک و ابطال کش (Cache Invalidation)

هنگامی که دسترسی‌های یک نقش ویرایش می‌شوند:
1. تغییرات در یک تراکنش (`BeginTransactionAsync`) روی دیتابیس اعمال می‌شوند.
2. بلافاصله پس از `CommitAsync`، کش مربوط به آن نقش با فراخوانی `RemoveAsync($"auth:role:{roleId}:perms")` یا `RemoveByTagAsync($"role:{roleId}")` باطل می‌شود تا تغییرات در لحظه برای تمام کاربران آن نقش اعمال شوند.
