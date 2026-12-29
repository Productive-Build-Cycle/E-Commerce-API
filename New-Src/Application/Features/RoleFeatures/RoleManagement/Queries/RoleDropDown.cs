using Application.Common.Helpers;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Common.Models.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.RoleFeatures.RoleManagement.Queries;

public class RoleDropDownQuery
    : CursorPagingOption<int>, IBaseRequest<CursorPaginatedList<BaseDropDown<int>, int>>
{
    public string Name { get; set; }
}

internal class RoleDropDownHandler(IApplicationDbContext context)
    : IBaseHandler<RoleDropDownQuery, CursorPaginatedList<BaseDropDown<int>, int>>
{
    public async Task<ApiResult<CursorPaginatedList<BaseDropDown<int>, int>>> Handle(RoleDropDownQuery request, CancellationToken cancellationToken)
    {
        var query = context.Roles.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(request.Name))
            query = query.Where(x => x.Title.Contains(request.Name) || x.Name.Contains(request.Name));

        var data = await query
            .Select(x => new BaseDropDown<int>
            {
                Id = x.Id,
                Value = x.Name
            })
            .ApplyCursorBasedPaginationAsync(request, cancellationToken);

        return ApiResult<CursorPaginatedList<BaseDropDown<int>, int>>.Success(data);
    }
}