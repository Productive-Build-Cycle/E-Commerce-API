using Application.Common.Helpers;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Common.Models.Pagination;
using Application.Features.ServiceFeatures.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.ServiceFeatures.Queries;

public class SearchServiceQuery
    : SearchServiceIm, IBaseRequest<PaginatedList<ServiceDto>>;

internal class SearchServiceHandler(IApplicationDbContext context)
    : IBaseHandler<SearchServiceQuery, PaginatedList<ServiceDto>>
{
    public async Task<ApiResult<PaginatedList<ServiceDto>>> Handle(SearchServiceQuery request, CancellationToken cancellationToken)
    {
        var query = context.Services.AsNoTracking().AsQueryable();

        if (request.Address is not null)
            query = query.Where(x => x.Address.Contains(request.Address));
        if (request.Description is not null)
            query = query.Where(x => x.Description.Contains(request.Description));
        if (request.ServiceIdentifier is not null)
            query = query.Where(x => x.ServiceIdentifier.Contains(request.ServiceIdentifier));
        if (request.ServiceName is not null)
            query = query.Where(x => x.ServiceName.Contains(request.ServiceName));

        var data = await query.ProjectToType<ServiceDto>().ApplyPageBasedPaginationAsync(request, cancellationToken);

        return ApiResult<PaginatedList<ServiceDto>>.Success(data);
    }
}