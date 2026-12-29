using Application.Common.Helpers;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Common.Models.Pagination;
using Application.Features.MenuFeature.MenuManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.MenuFeature.MenuManagement.Queries;

public class SearchMenuQuery : SearchMenuDto, IBaseRequest<PaginatedList<MenuDto>>;

internal class SearchMenuHandler(IApplicationDbContext context) : IBaseHandler<SearchMenuQuery, PaginatedList<MenuDto>>
{
    public async Task<ApiResult<PaginatedList<MenuDto>>> Handle(SearchMenuQuery request, CancellationToken cancellationToken)
    {
        var query = (from m in context.Menus
                     from pm in context.Menus.Where(x => x.Id == m.ParentId).DefaultIfEmpty()
                     select new MenuDto
                     {
                         Id = m.Id,
                         IsActive = m.IsActive,
                         Icon = m.Icon,
                         ParentId = m.ParentId,
                         ParentTitle = m.ParentId != null ? pm.Title : null,
                         Priority = m.Priority,
                         Route = m.Route,
                         Title = m.Title,
                     }).AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Title))
            query = query.Where(x => x.Title.Contains(request.Title));
        if (!string.IsNullOrWhiteSpace(request.Route))
            query = query.Where(x => x.Route.Contains(request.Route));
        if (request.ParentId is not null)
            query = query.Where(x => x.ParentId == request.ParentId);
        if (request.IsActive is not null)
            query = query.Where(x => x.IsActive == request.IsActive);
        if (request.Priority is not null)
            query = query.Where(x => x.Priority == request.Priority);

        var data = await query.ApplyPageBasedPaginationAsync(request, cancellationToken);

        return ApiResult<PaginatedList<MenuDto>>.Success(data);
    }
}