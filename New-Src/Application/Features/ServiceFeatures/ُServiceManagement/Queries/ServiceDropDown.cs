using Application.Common.Helpers;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Common.Models.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.ServiceFeatures.Queries;

public class ServiceDropDownQuery
    : CursorPagingOption<int>, IBaseRequest<CursorPaginatedList<BaseDropDown<int>, int>>
{
    public string Search { get; set; }
}

internal class ServiceDropDownHandler(IApplicationDbContext context)
    : IBaseHandler<ServiceDropDownQuery, CursorPaginatedList<BaseDropDown<int>, int>>
{
    public async Task<ApiResult<CursorPaginatedList<BaseDropDown<int>, int>>> Handle(ServiceDropDownQuery request, CancellationToken cancellationToken)
    {
        var query = context.Services.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(request.Search))
            query = query.Where(x => x.ServiceName.Contains(request.Search) || x.ServiceIdentifier.Contains(request.Search));

        var data = await query
            .Select(x => new BaseDropDown<int>()
            {
                Id = x.Id,
                Value = x.ServiceName
            })
            .ApplyCursorBasedPaginationAsync(request, cancellationToken);

        return ApiResult<CursorPaginatedList<BaseDropDown<int>, int>>.Success(data);
    }
}