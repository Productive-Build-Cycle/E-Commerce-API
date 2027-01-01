using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.MenuFeature.MenuRelations.Queries;

public class MenuRoleDropDownQuery
    : IBaseRequest<IEnumerable<BaseDropDown<int>>>
{
    [RequiredFa, DisplayName("منو")]
    public int MenuId { get; set; }
    public string RoleTitle { get; set; }
}

internal class MenuRoleDropDownHandler(IApplicationDbContext context)
    : IBaseHandler<MenuRoleDropDownQuery, IEnumerable<BaseDropDown<int>>>
{
    public async Task<ApiResult<IEnumerable<BaseDropDown<int>>>> Handle(MenuRoleDropDownQuery request, CancellationToken cancellationToken)
    {
        var roleQuery = context.Roles.AsNoTracking();

        if (!string.IsNullOrEmpty(request.RoleTitle))
            roleQuery = roleQuery.Where(x => x.Title.Contains(request.RoleTitle));

        var data = await (
            from r in roleQuery
            join rm in context.RoleMenus.Where(x => x.MenuId == request.MenuId)
                on r.Id equals rm.RoleId into joinedRoleMenu
            from subRm in joinedRoleMenu.DefaultIfEmpty()
            orderby r.Id
            select new BaseDropDown<int>
            {
                Id = r.Id,
                Value = r.Title,
                IsSelected = subRm != null
            }
        ).ToListAsync(cancellationToken);

        return ApiResult<IEnumerable<BaseDropDown<int>>>.Success(data);
    }
}