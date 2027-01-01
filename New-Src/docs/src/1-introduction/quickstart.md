# راه‌اندازی اولیه و پیشنیازها

برای اجرای **AuroraBase** در محیط توسعه، به ابزارهای زیر نیاز دارید:

## پیشنیازها

- **.NET SDK** (نسخه منطبق با پروژه)
- **SQL Server** یا **PostgreSQL** (بسته به تنظیمات `Infrastructure`)
- **Redis** (اختیاری برای کش توزیع‌شده در `Aurora.Cache`)

## کلون و اجرای پروژه

```bash
git clone https://github.com/AuroraBase/AuroraBase.git
cd AuroraBase
dotnet restore
dotnet build
```

## اجرای لایه API

```bash
dotnet run --project Api/Api.csproj
```

پس از اجرا، مستندات Swagger/OpenAPI در محیط `Development` در دسترس خواهد بود.

