using Application.Common.Interfaces.ExternalServices;
using Application.Common.Interfaces;
using Infrastructure.ExternalService.SmsService;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Interceptors;
using Infrastructure.Persistence.Seeders;
using Infrastructure.Security.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var aa = configuration.GetConnectionString("DefaultConnection");
        // DbContext با Interceptors
        services.AddDbContext<MyContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(MyContext).Assembly.FullName))
                .LogTo(message => Debug.WriteLine(message), LogLevel.Information);

            // ✅ اضافه کردن Interceptor
            options.AddInterceptors(new AuditableEntityInterceptor());
        });

        // DbContext
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<MyContext>());
        services.AddScoped<IAuthorizationHandler, DynamicPermissionHandler>();
        services.AddScoped<IAuthorizationHandler, OrganizationScopeHandler>();
        services.AddSingleton<IAuthorizationPolicyProvider, OrganizationScopePolicyProvider>();
        
        services.AddTransient<ISmsService, SmsIrService>();
        return services;
    }

    //  متد کمکی برای Seed کردن داده‌ها
    public static async Task SeedDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MyContext>();

        await context.Database.MigrateAsync();
        await DefaultDataSeeder.SeedAsync(context);
        await ServiceDataSeeder.SeedAsync(context);
    }
}
