using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.UsersFeature.UserRelations.Queries;

public class UserRoleDropDownQuery : IBaseRequest<IEnumerable<BaseDropDown<int>>>
{
    public long UserId { get; set; }
    public string Search { get; set; }
}

internal class UserRoleDropDownHandler(IApplicationDbContext context)
    : IBaseHandler<UserRoleDropDownQuery, IEnumerable<BaseDropDown<int>>>
{
    public async Task<ApiResult<IEnumerable<BaseDropDown<int>>>> Handle(UserRoleDropDownQuery request, CancellationToken cancellationToken)
    {
        var roleQuery = context.Roles.AsNoTracking();

        if (!string.IsNullOrEmpty(request.Search))
            roleQuery = roleQuery.Where(x => x.Title.Contains(request.Search));

        var data = await (
            from r in roleQuery
            join ur in context.UserRoles.Where(x => x.UserId == request.UserId)
                on r.Id equals ur.RoleId into joined
            from subUr in joined.DefaultIfEmpty()
            select new BaseDropDown<int>
            {
                Id = r.Id,
                Value = r.Title,
                IsSelected = subUr != null
            }
        ).ToListAsync(cancellationToken);

        return ApiResult<IEnumerable<BaseDropDown<int>>>.Success(data);
    }
}