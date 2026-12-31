using Core.Entities.Auth;
using Core.Entities.Auth.Relation;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Seeders;

public static class ServiceDataSeeder
{
    private static readonly (string Controller, string[] Actions)[] CanonicalEndpoints =
    [
        ("Organizations", ["Register", "GetMyOrganizations", "GetCurrentOrganization", "UpdateCurrentOrganization"]),
        ("Setting", ["GetAll", "Add", "Update"]),
        ("Auth", ["GetCaptcha", "RegisterWithOtp", "SendOtp", "LoginWithOtp", "RefreshToken", "Logout", "SearchSession", "RevokeSession"]),
        ("Menu", ["Add", "Update", "ChangeStatus", "Delete", "Search", "DropDown", "MenuVersion", "SideBar", "MenuServiceDropDown", "ManageServices", "MenuRoleDropDown", "ManageRoles"]),
        ("Role", ["Add", "Update", "Delete", "Search", "DropDown", "ServiceDropDown", "ManageServices", "MenuDropDown", "ManageMenus", "AddClaim", "UpdateClaim", "DeleteClaim", "GetRoleClaims"]),
        ("Service", ["Add", "Update", "Delete", "Search", "DropDown", "RolesDropDown", "ManageRoles"]),
        ("User", ["Add", "ChangeStatus", "Search", "UserRoleDropDown", "ManageRoles", "AddUserClaim", "UpdateUserClaim", "DeleteUserClaim", "GetUserClaim"])
    ];

    private static readonly HashSet<string> UserAllowedIdentifiers = new(StringComparer.OrdinalIgnoreCase)
    {
        "Auth.Logout",
        "Auth.RefreshToken",
        "Auth.SearchSession",
        "Auth.RevokeSession",
        "Menu.SideBar",
        "Menu.MenuVersion"
    };

    public static async Task SeedAsync(MyContext context)
    {
        await SeedServicesAsync(context);
        await SeedRoleServicesAsync(context);
    }

    private static async Task SeedServicesAsync(MyContext context)
    {
        var existingIdentifiers = (await context.Services
            .AsNoTracking()
            .Select(s => s.ServiceIdentifier)
            .ToListAsync())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var missingServices = new List<Service>();

        foreach (var (controller, actions) in CanonicalEndpoints)
        {
            foreach (var action in actions)
            {
                var identifier = $"{controller}.{action}";
                if (existingIdentifiers.Contains(identifier))
                {
                    continue;
                }

                missingServices.Add(new Service
                {
                    ServiceName = controller,
                    ServiceIdentifier = identifier,
                    Address = $"/{controller}/{action}"
                });
            }
        }

        if (missingServices.Count > 0)
        {
            await context.Services.AddRangeAsync(missingServices);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedRoleServicesAsync(MyContext context)
    {
        var roles = await context.Roles
            .AsNoTracking()
            .Where(r => r.Id == 1 || r.Id == 2 || r.Id == 3)
            .Select(r => r.Id)
            .ToListAsync();

        var existingRoleIds = roles.ToHashSet();
        if (existingRoleIds.Count == 0)
        {
            return;
        }

        var allServices = await context.Services
            .AsNoTracking()
            .Select(s => new { s.Id, s.ServiceName, s.ServiceIdentifier })
            .ToListAsync();

        var existingLinks = (await context.RoleServices
            .AsNoTracking()
            .Select(rs => new { rs.RoleId, rs.ServiceId })
            .ToListAsync())
            .Select(rs => (rs.RoleId, rs.ServiceId))
            .ToHashSet();

        var missingLinks = new List<RoleService>();

        foreach (var service in allServices)
        {
            // SuperAdmin (1): ALL services
            if (existingRoleIds.Contains(1) && !existingLinks.Contains((1, service.Id)))
            {
                missingLinks.Add(new RoleService { RoleId = 1, ServiceId = service.Id });
            }

            // Admin (2): All services EXCEPT Service.* and Setting.Add / Setting.Update
            if (existingRoleIds.Contains(2) &&
                !string.Equals(service.ServiceName, "Service", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(service.ServiceIdentifier, "Setting.Add", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(service.ServiceIdentifier, "Setting.Update", StringComparison.OrdinalIgnoreCase) &&
                !existingLinks.Contains((2, service.Id)))
            {
                missingLinks.Add(new RoleService { RoleId = 2, ServiceId = service.Id });
            }

            // User (3): Organizations.* + Auth.Logout/RefreshToken/SearchSession/RevokeSession + Menu.SideBar/MenuVersion
            if (existingRoleIds.Contains(3) &&
                (string.Equals(service.ServiceName, "Organizations", StringComparison.OrdinalIgnoreCase) ||
                 UserAllowedIdentifiers.Contains(service.ServiceIdentifier)) &&
                !existingLinks.Contains((3, service.Id)))
            {
                missingLinks.Add(new RoleService { RoleId = 3, ServiceId = service.Id });
            }
        }

        if (missingLinks.Count > 0)
        {
            await context.RoleServices.AddRangeAsync(missingLinks);
            await context.SaveChangesAsync();
        }
    }
}

