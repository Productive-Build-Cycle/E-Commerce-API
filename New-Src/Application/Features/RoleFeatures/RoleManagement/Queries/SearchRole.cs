using Application.Common.Helpers;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Common.Models.Pagination;
using Application.Features.RoleFeatures.RoleManagement.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.RoleFeatures.RoleManagement.Queries;

public class SearchRoleQuery : RoleIm, IBaseRequest<PaginatedList<RoleDto>>;

internal class SearchRoleHandler(IApplicationDbContext context) : IBaseHandler<SearchRoleQuery, PaginatedList<RoleDto>>
{
    public async Task<ApiResult<PaginatedList<RoleDto>>> Handle(SearchRoleQuery request, CancellationToken cancellationToken)
    {
        var q = context.Roles.AsNoTracking().ProjectToType<RoleDto>();

        if (!string.IsNullOrEmpty(request.Name))
            q = q.Where(x => x.Name.Contains(request.Name));
        if (!string.IsNullOrEmpty(request.Title))
            q = q.Where(x => x.Title.Contains(request.Title));

        var res = await q.ApplyPageBasedPaginationAsync(request, cancellationToken);
        return ApiResult<PaginatedList<RoleDto>>.Success(res);
    }
}