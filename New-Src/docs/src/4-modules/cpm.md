# مدیریت متمرکز پکیج‌ها (CPM)

در راه‌حل‌های ماژولار مانند **AuroraBase** که شامل ده‌ها پروژه (`Api`، `Application`، `Infrastructure`، `Aurora.*`) است، مدیریت نسخه پکیج‌های NuGet در تک‌تک فایل‌های `.csproj` باعث **تداخل نسخه (Version Drift)** و **Diamond Dependency Conflicts** می‌شود.

---

## راه‌حل: `Directory.Packages.props`

با فعال‌سازی **Central Package Management (CPM)** در ریشه مخزن:
1. تمام نسخه‌ها فقط یک بار در `Directory.Packages.props` تعریف می‌شوند.
2. در فایل‌های `.csproj` پروژه‌ها، تنها نام پکیج بدون `Version` نوشته می‌شود.

```xml
<!-- Directory.Packages.props -->
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>
  <ItemGroup>
    <PackageVersion Include="MediatR" Version="12.4.1" />
    <PackageVersion Include="Serilog.AspNetCore" Version="8.0.3" />
    <PackageVersion Include="SixLabors.ImageSharp" Version="3.1.5" />
  </ItemGroup>
</Project>
```

> 💡 **نکته**: برای ارتقای یک کتابخانه در کل راه‌حل، کافیست فقط یک خط در `Directory.Packages.props` را تغییر دهید.
