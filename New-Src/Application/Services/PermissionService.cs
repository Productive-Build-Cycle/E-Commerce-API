using Application.Common.Interfaces;
using Application.Common.Interfaces.Services;
using Aurora.Cache.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Application.Services;

public class PermissionService(IApplicationDbContext context, ICacheService cache) : IPermissionService
{
    private const string SecurityGroup = "Security";
    private const string SuperAdminsKey = "SuperAdminIds";

    public async Task<bool> HasPermissionAsync(long userId, string permissionIdentifier, CancellationToken ct = default)
    {
        var roleIds = await GetUserRoleIdsAsync(userId, ct);

        if (roleIds == null || roleIds.Count == 0)
            return false;

        var superAdminsSetting = await context.Settings
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Key == SuperAdminsKey && s.Group == SecurityGroup, ct);

        var ids = !string.IsNullOrWhiteSpace(superAdminsSetting?.Value)
            ? JsonSerializer.Deserialize<List<long>>(superAdminsSetting.Value) ?? []
            : [];

        var isSuperAdmin = ids.Any(id => roleIds.Contains((int)id));

        if (isSuperAdmin)
            return true;

        var tasks = new List<Task<HashSet<string>>>(roleIds.Count);
        foreach (var roleId in roleIds)
        {
            tasks.Add(GetPermittedIdentifiersAsync(roleId, ct));
        }

        var allRolesPermissions = await Task.WhenAll(tasks);

        foreach (var rolePerms in allRolesPermissions)
        {
            if (rolePerms != null && rolePerms.Contains(permissionIdentifier))
            {
                return true;
            }
        }

        return false;
    }

    public async Task<HashSet<string>> GetUserPermissionsAsync(long userId, CancellationToken ct = default)
    {
        var roleIds = await GetUserRoleIdsAsync(userId, ct);

        if (roleIds == null || roleIds.Count == 0)
            return [];

        var tasks = roleIds.Select(id => GetPermittedIdentifiersAsync(id, ct));
        var results = await Task.WhenAll(tasks);

        var aggregatedPermissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var result in results)
        {
            if (result != null)
            {
                aggregatedPermissions.UnionWith(result);
            }
        }

        return aggregatedPermissions;
    }

    private Task<List<int>> GetUserRoleIdsAsync(long userId, CancellationToken ct)
        => cache.GetOrSetAsync(
            $"auth:user:{userId}:roles",
            () => context.UserRoles
                .AsNoTracking()
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.RoleId)
                .ToListAsync(ct),
            cancellationToken: ct);

    private Task<HashSet<string>> GetPermittedIdentifiersAsync(int roleId, CancellationToken ct)
        => cache.GetOrSetAsync(
            $"auth:role:{roleId}:perms",
            async () =>
            {
                var list = await context.RoleServices
                    .AsNoTracking()
                    .Where(rs => rs.RoleId == roleId)
                    .Select(rs => rs.Service.ServiceIdentifier)
                    .ToListAsync(ct);

                return new HashSet<string>(list, StringComparer.OrdinalIgnoreCase);
            },
            cancellationToken: ct);
}