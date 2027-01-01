// Infrastructure/Persistence/Seeders/DefaultDataSeeder.cs

using Core.Entities;
using Core.Entities.Auth;
using Core.Entities.Auth.Relation;
using Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Seeders;

public static class DefaultDataSeeder
{
    public static async Task SeedAsync(MyContext context)
    {
        // Seed Roles
        if (!await context.Roles.AnyAsync())
        {
            var roles = new List<Role>
            {
                new() { Name = "SuperAdmin", Title = "مدیر سیستم خفن" },
                new() { Name = "Admin", Title = "مدیر سیستم" },
                new() { Name = "User", Title = "کاربر عادی" }
            };

            await context.Roles.AddRangeAsync(roles);
            await context.SaveChangesAsync();
        }

        // Seed Settings (تنظیمات حیاتی و ادغام‌شده)
        var targetSettings = new List<Setting>
        {
            // Security
            new() { Group = "Security", Key = "SuperAdminIds", Value = "[1]", DataType = ESettingDataType.Json, Description = "لیست ID کاربران سوپر ادمین" },
            new() { Group = "Security", Key = "UserRoleId", Value = "3", DataType = ESettingDataType.Int, Description = "ID نقش پیش‌فرض کاربر عادی" },

            // General
            new() { Group = "General", Key = "TestMode", Value = "true", DataType = ESettingDataType.Bool },
            new() { Group = "General", Key = "ResetPasswordRoute", Value = "ResetPassword?Token=", DataType = ESettingDataType.String, Description = "مسیر آدرس بازنشانی کلمه عبور" },
            new() { Group = "General", Key = "BackUrl", Value = "http://base.auroradev.ir/", DataType = ESettingDataType.String, Description = "آدرس بکند" },
            new() { Group = "General", Key = "FrontUrl", Value = "http://basefront.auroradev.ir/", DataType = ESettingDataType.String, Description = "آدرس فرانت" },
            new() { Group = "General", Key = "MenuVersion", Value = "1", DataType = ESettingDataType.Int, Description = "ورژن منو" },

            // JwtSettings
            new() { Group = "JwtSettings", Key = "SecretKey", Value = "q7R2mP9vX4nK8zL1wT6yB3cH5jF0gD8sA4eN2uM6xV9rK7pW5qZ3tY1", DataType = ESettingDataType.String, Description = "کلید توکن" },
            new() { Group = "JwtSettings", Key = "Issuer", Value = "ECommerce", DataType = ESettingDataType.String, Description = "سازنده توکن" },
            new() { Group = "JwtSettings", Key = "Audience", Value = "ECommerce", DataType = ESettingDataType.String, Description = "استفاده کننده توکن" },
            new() { Group = "JwtSettings", Key = "AccessTokenExpirationMinutes", Value = "300", DataType = ESettingDataType.Int, Description = "زمان انقضای اکسس توکن به دقیقه" },
            new() { Group = "JwtSettings", Key = "RefreshTokenExpirationDays", Value = "7", DataType = ESettingDataType.Int, Description = "زمان انقضای رفرش توکن به روز" },

        };

        var existingKeys = await context.Settings
            .Select(s => new { s.Group, s.Key })
            .ToListAsync();

        var existingSet = existingKeys
            .Select(x => (x.Group, x.Key))
            .ToHashSet();

        var missingSettings = targetSettings
            .Where(s => !existingSet.Contains((s.Group, s.Key)))
            .ToList();

        if (missingSettings.Count > 0)
        {
            await context.Settings.AddRangeAsync(missingSettings);
            await context.SaveChangesAsync();
        }

        // Seed Menus
        if (!await context.Menus.AnyAsync())
        {
            var menus = new List<Menu>
            {
                new() { Title = "داشبورد", Route = "/dashboard" },
                new() { Title = "کاربران", Route = "/users" },
                new() { Title = "تنظیمات", Route = "/settings" }
            };

            await context.Menus.AddRangeAsync(menus);
            await context.SaveChangesAsync();
        }

        // Seed Services (برای تست مجوزدهی پویا)
        if (!await context.Services.AnyAsync())
        {
            var services = new List<Service>
            {
                new() { ServiceName = "Auth", ServiceIdentifier = "Auth.Logout", Address = "/Auth/Logout" }
            };
            await context.Services.AddRangeAsync(services);
            await context.SaveChangesAsync();
        }

        // انتساب مجوز Auth.Logout به نقش SuperAdmin
        if (!await context.RoleServices.AnyAsync())
        {
            await context.RoleServices.AddAsync(new Core.Entities.Auth.Relation.RoleService { RoleId = 1, ServiceId = 1 });
            await context.SaveChangesAsync();
        }

        if(!await context.Users.AnyAsync())
        {
            var superAdmin = new User
            {
                FName = "Reza",
                LName = "Kr",
                PhoneNumber = "09039463685",
                Status = EUserStatus.Active,
                LastLoginDate = DateTime.UtcNow,
                CreatedDate = DateTime.UtcNow,
                LastUpdateDate = DateTime.UtcNow,
                UserRoles =
                [
                    new UserRole { RoleId = 1 } // انتساب نقش SuperAdmin
                ]
            };
            await context.Users.AddAsync(superAdmin);
            await context.SaveChangesAsync();
        }
    }
}
