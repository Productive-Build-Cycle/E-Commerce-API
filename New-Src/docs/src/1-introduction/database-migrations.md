# کانفیگ دیتابیس و مایگریشن

تنظیمات اتصال به دیتابیس در فایل `appsettings.json` در لایه `Api` قرار دارد و پیاده‌سازی `DbContext` در لایه `Infrastructure` انجام می‌شود.

## تنظیم Connection String

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AuroraBaseDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## ایجاد و اعمال Migration

برای ایجاد یک مایگریشن جدید و اعمال آن روی دیتابیس از دستورات زیر استفاده کنید:

```bash
dotnet ef migrations add InitialCreate --project Infrastructure --startup-project Api
dotnet ef database update --project Infrastructure --startup-project Api
```

> **نکته**: تمام تغییرات مربوط به جداول و ایندکس‌ها باید در لایه `Infrastructure` و از طریق `IEntityTypeConfiguration<T>` مدیریت شوند.

