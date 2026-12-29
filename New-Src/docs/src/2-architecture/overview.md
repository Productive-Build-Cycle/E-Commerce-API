# معماری هسته و دسترسی به داده

معماری **AuroraBase** بر پایه جداسازی مسئولیت‌ها (Separation of Concerns) و سادگی در توسعه بنا شده است. به جای ایجاد لایه‌های انتزاعی سنگین و Repositoryهای تکراری، لایه `Application` مستقیماً از طریق اینترفیس `IApplicationDbContext` با دیتابیس کار می‌کند.

## جریان داده در سیستم

1. درخواست وارد کنترلر در لایه `Api` می‌شود.
2. کنترلر درخواست را به `MediatR` ارسال می‌کند.
3. Behaviorهای پایپ‌لاین (مانند Validation، Logging و Caching) اجرا می‌شوند.
4. Handler مربوطه با استفاده از `IApplicationDbContext` و `Query Extensions` عملیات را انجام داده و نتیجه را برمی‌گرداند.

