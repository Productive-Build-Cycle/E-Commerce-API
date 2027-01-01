# افزودن یک فیچر جدید (قدم به قدم)

در این راهنما، مراحل کامل اضافه کردن یک قابلیت جدید (مثلاً مدیریت **محصولات - Product**) را از صفر تا صد در معماری **AuroraBase** مرور می‌کنیم.

---

## گام ۱: تعریف Entity در لایه `Core`

فایل `Core/Entities/Product.cs` را ایجاد کنید:

```csharp
namespace Core.Entities;

public sealed class Product : BaseEntity, IAuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; }
    public DateTime? LastUpdateDate { get; set; }
}
```

---

## گام ۲: ثبت در `IApplicationDbContext` و پیکربندی در `Infrastructure`

۱. `DbSet<Product> Products { get; }` را به `IApplicationDbContext` اضافه کنید.
۲. پیکربندی جدول را در `Infrastructure/Persistence/Configurations/ProductConfiguration.cs` بنویسید:

```csharp
public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.HasIndex(p => p.Title).IsUnique().HasFilter("[IsActive] = 1");
    }
}
```

---

## گام ۳: ایجاد Command / Query و DTO در `Application`

در مسیر `Application/Features/Products/`، DTO و Query را با پشتیبانی از کشینگ خودکار (`ICacheableQuery`) تعریف کنید:

```csharp
public sealed record ProductDto(Guid Id, string Title, decimal Price);

public sealed record GetProductsQuery : IRequest<ApiResult<List<ProductDto>>>, ICacheableQuery
{
    public string CacheKey => "products:all";
    public TimeSpan? Expiration => TimeSpan.FromMinutes(10);
    public string[]? Tags => ["products"];
}
```

---

## گام ۴: پیاده‌سازی Handler با `IApplicationDbContext`

```csharp
public sealed class GetProductsHandler(IApplicationDbContext context)
    : IRequestHandler<GetProductsQuery, ApiResult<List<ProductDto>>>
{
    public async Task<ApiResult<List<ProductDto>>> Handle(GetProductsQuery request, CancellationToken ct)
    {
        var items = await context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ProjectToType<ProductDto>()
            .ToListAsync(ct);

        return ApiResult<List<ProductDto>>.Success(items);
    }
}
```

---

## گام ۵: ایجاد Endpoint در `Api`

کنترلر جدید را با ارث‌بری از `BaseController` در `Api/Controllers/ProductsController.cs` بسازید:

```csharp
[Route("api/[controller]")]
public sealed class ProductsController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetAll(CancellationToken ct)
        => Sender(new GetProductsQuery(), ct);
}
```

> 💡 **نکته**: پس از اضافه کردن Entity جدید، اجرای دستور `dotnet ef migrations add AddProduct --project Infrastructure --startup-project Api` را فراموش نکنید.
