using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Features.MenuFeature.MenuManagement.Models;
using Aurora.Jwt.Helpers;
using Core.Entities.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.MenuFeature.MenuManagement.Queries;

public class SideBarMenuQuery : IBaseRequest<IEnumerable<MenuDto>>;

internal class SideBarMenuHandler(IApplicationDbContext context, IHttpContextAccessor accessor)
    : IBaseHandler<SideBarMenuQuery, IEnumerable<MenuDto>>
{
    public async Task<ApiResult<IEnumerable<MenuDto>>> Handle(SideBarMenuQuery request, CancellationToken cancellationToken)
    {
        var userid = accessor.GetUserId<long>();

        var userRoles = await context.UserRoles
            .AsNoTracking()
            .Where(ur => ur.UserId == userid)
            .Select(ur => ur.RoleId)
            .ToListAsync(cancellationToken);

        var menues = await (from rm in context.RoleMenus.AsNoTracking()
                            where userRoles.Contains(rm.RoleId)
                            join m in context.Menus.AsNoTracking() on rm.MenuId equals m.Id
                            select m)
            .Distinct()
            .ToListAsync(cancellationToken);

        return ApiResult<IEnumerable<MenuDto>>.Success(Map(menues));
    }

    private static IEnumerable<MenuDto> Map(IEnumerable<Menu> orgList, long? parentId = null, string parentTitle = default)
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
                SubMenus = [.. Map(orgList, x.Id, x.Title)],
            });
}