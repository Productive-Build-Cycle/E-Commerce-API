using Application.Common.Helpers;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Common.Models.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.MenuFeature.MenuManagement.Queries;

public class MenuDropDownQuery : CursorPagingOption<int>
    , IBaseRequest<CursorPaginatedList<BaseDropDown<int>, int>>
{
    public string Title { get; set; }
}

internal class MenuDropDownHandler(IApplicationDbContext context)
    : IBaseHandler<MenuDropDownQuery, CursorPaginatedList<BaseDropDown<int>, int>>
{
    public async Task<ApiResult<CursorPaginatedList<BaseDropDown<int>, int>>> Handle(MenuDropDownQuery request, CancellationToken cancellationToken)
    {
        var query = context.Menus.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(request.Title))
            query = query.Where(x => x.Title.Contains(request.Title));

        var data = await query
            .Select(x => new BaseDropDown<int>
            {
                Id = x.Id,
                Value = x.Title
            })
            .ApplyCursorBasedPaginationAsync(request, cancellationToken);

        return ApiResult<CursorPaginatedList<BaseDropDown<int>, int>>.Success(data);
    }
}