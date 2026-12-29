using Application.Common.Interfaces;
using Application.Common.Interfaces.Services;
using Application.Features.AuthFeature.AuthManagement.Models;
using Application.Features.MenuFeature.MenuManagement.Models;
using Application.Features.RoleFeatures.RoleManagement.Models;
using Application.Features.ServiceFeatures.Models;
using Aurora.Jwt.Models;
using Aurora.Jwt.Services.Jwt;
using Core.Entities.Auth;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class AuthService(
    IApplicationDbContext context,
    IJwtService jwtService,
    IDeviceService deviceService) : IAuthService
{

    public async Task<TokenVm> GenerateAuthTokensAndSessionAsync(User user, CancellationToken ct)
    {
        // 1. دریافت اطلاعات دستگاه
        var clientInfo = deviceService.GetClientInfo();
        var jwt = await GetJwtSettingsAsync(ct);
        // 2. تولید JTI و Refresh Token
        var jti = Guid.NewGuid().ToString("N");
        var refreshToken = JwtService.GenerateRefreshToken();
        var accessTokenExpiration = TimeSpan.FromMinutes(jwt.AccessTokenExpirationMinutes);
        var refreshTokenExpiration = TimeSpan.FromDays(jwt.RefreshTokenExpirationDays);

        // 3. ایجاد نشست (Session)
        var session = new Session
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Jti = jti,
            RefreshToken = refreshToken,
            ExpireDate = DateTime.UtcNow.Add(refreshTokenExpiration),
            DeviceName = $"{clientInfo.OperatingSystem} - {clientInfo.Browser}",
            IsRevoked = false
        };
        await context.Sessions.AddAsync(session, ct);

        // 4. دریافت نقش‌ها و منوها
        var (roleNames, userMenus, userServices) = await GetUserAuthDataAsync(user.Id, ct);
        
        // 5. تولید Access Token
        var payload = new TokenPayload
        {
            UserId = user.Id,
            Username = user.UserName,
            PhoneNumber = user.PhoneNumber,
            Jti = jti,
            Roles = roleNames,
        };
        var accessToken = jwtService.GenerateAccessToken(payload);

        // 6. ذخیره تغییرات (در Command اصلی SaveChangesAsync صدا زده می‌شود)
        // توجه: در این متد، SaveChangesAsync را صدا نمی‌زنیم تا Command اصلی بتواند آن را در تراکنش مدیریت کند.
        return new TokenVm
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpireTime = DateTime.UtcNow.Add(accessTokenExpiration),
            Roles = roleNames,
            Menus = userMenus,
            Services = userServices,
        };
    }

    public async Task<TokenVm> RotateTokensAndSessionAsync(User user, Session oldSession, CancellationToken ct)
    {
        var jwt = await GetJwtSettingsAsync(ct);
        // 1. تولید JTI و Refresh Token جدید
        var newJti = Guid.NewGuid().ToString("N");
        var newRefreshToken = JwtService.GenerateRefreshToken();
        var accessTokenExpiration = TimeSpan.FromMinutes(jwt.AccessTokenExpirationMinutes);
        var refreshTokenExpiration = TimeSpan.FromDays(jwt.RefreshTokenExpirationDays);

        // 2. به‌روزرسانی نشست قدیمی (Revoke کردن آن)
        oldSession.Revoke();
        context.Sessions.Update(oldSession);

        // 3. ایجاد نشست جدید
        var newSession = new Session
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Jti = newJti,
            RefreshToken = newRefreshToken,
            ExpireDate = DateTime.UtcNow.Add(refreshTokenExpiration),
            DeviceName = oldSession.DeviceName, // اطلاعات دستگاه را حفظ می‌کنیم
            IsRevoked = false
        };
        await context.Sessions.AddAsync(newSession, ct);

        // 4. دریافت نقش‌ها و منوها
        var (roleNames, userMenus, userServices) = await GetUserAuthDataAsync(user.Id, ct);

        // 5. تولید Access Token جدید
        var payload = new TokenPayload
        {
            UserId = user.Id,
            Username = user.UserName,
            PhoneNumber = user.PhoneNumber,
            Jti = newJti,
            Roles = roleNames,
        };
        var newAccessToken = jwtService.GenerateAccessToken(payload);

        return new TokenVm
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            ExpireTime = DateTime.UtcNow.Add(accessTokenExpiration),
            Roles = roleNames,
            Menus = userMenus,
            Services = userServices
        };
    }

    private async Task<JwtSettings> GetJwtSettingsAsync(CancellationToken ct)
    {
        var settings = await context.Settings
            .AsNoTracking()
            .Where(s => s.Group == "JwtSettings")
            .ToListAsync(ct);

        var jwt = new JwtSettings();
        foreach (var setting in settings)
        {
            var prop = typeof(JwtSettings).GetProperty(setting.Key);
            if (prop != null && prop.CanWrite && !string.IsNullOrEmpty(setting.Value))
            {
                var converted = Convert.ChangeType(setting.Value, prop.PropertyType);
                prop.SetValue(jwt, converted);
            }
        }
        return jwt;
    }

    private async Task<(List<string> RoleNames, List<MenuDto> UserMenus, List<ServiceDto> UserServices)> GetUserAuthDataAsync(long userId, CancellationToken ct)
    {
        var userRoles = await context.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .Join(context.Roles.AsNoTracking(), ur => ur.RoleId, r => r.Id, (ur, r) => new RoleDto
            {
                Id = r.Id,
                Name = r.Name,
                Title = r.Title
            })
            .ToListAsync(ct);

        var roleNames = userRoles.Select(r => r.Name).ToList();
        var userRoleIds = userRoles.Select(r => r.Id).ToList();

        var menus = await (from rm in context.RoleMenus.AsNoTracking()
                           where userRoleIds.Contains(rm.RoleId)
                           join m in context.Menus.AsNoTracking() on rm.MenuId equals m.Id
                           select m).Distinct().ToListAsync(ct);
        List<MenuDto> userMenus = [.. MapMenus(menus)];

        List<ServiceDto> userServices = await (from rs in context.RoleServices.AsNoTracking()
                                               where userRoleIds.Contains(rs.RoleId)
                                               join s in context.Services.AsNoTracking() on rs.ServiceId equals s.Id
                                               select s).Distinct().ProjectToType<ServiceDto>().ToListAsync(ct);

        return (roleNames, userMenus, userServices);
    }

    private static IEnumerable<MenuDto> MapMenus(IEnumerable<Menu> orgList, long? parentId = null, string parentTitle = default)
        => orgList
            .Where(x => x.ParentId == parentId)
            .DistinctBy(x => x.Id)
            .OrderBy(x => x.Priority)
            .Select(x => new MenuDto
            {
                Id = x.Id,
                IsActive = x.IsActive,
                Priority = x.Priority,
                ParentId = x.ParentId,
                ParentTitle = parentTitle,
                Route = x.Route,
                Title = x.Title,
                Icon = x.Icon,
                SubMenus = [.. MapMenus(orgList, x.Id, x.Title)],
            });
}