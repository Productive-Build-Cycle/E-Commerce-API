using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.RoleFeatures.RoleRelations.Queries;

public class RoleMenuDropDownQuery : IBaseRequest<IEnumerable<BaseDropDown<int>>>
{
    [RequiredFa, DisplayName("نقش")]
    public int RoleId { get; set; }
    public string Search { get; set; }
}

internal class RoleMenuDropDownHandler(IApplicationDbContext context)
    : IBaseHandler<RoleMenuDropDownQuery, IEnumerable<BaseDropDown<int>>>
{
    public async Task<ApiResult<IEnumerable<BaseDropDown<int>>>> Handle(RoleMenuDropDownQuery request, CancellationToken cancellationToken)
    {
        var menuQuery = context.Menus.AsNoTracking();

        if (!string.IsNullOrEmpty(request.Search))
            menuQuery = menuQuery.Where(x => x.Title.Contains(request.Search));

        var menus = await (
            from m in menuQuery
            join rm in context.RoleMenus.Where(x => x.RoleId == request.RoleId)
                on m.Id equals rm.MenuId into joinedRoleMenu
            from subRm in joinedRoleMenu.DefaultIfEmpty()
            orderby m.Id
            select new BaseDropDown<int>
            {
                Id = m.Id,
                Value = m.Title,
                IsSelected = subRm != null
            }
        ).ToListAsync(cancellationToken);

        return ApiResult<IEnumerable<BaseDropDown<int>>>.Success(menus);
    }
}