using Application.Common.Helpers;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Common.Models.Pagination;
using Application.Features.UsersFeature.UserManagement.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.UsersFeature.UserManagement.Queries;

public class UserSearchQuery
    : UserIm, IBaseRequest<PaginatedList<UserDto>>;

internal class UserSearchHandler(IApplicationDbContext context)
    : IBaseHandler<UserSearchQuery, PaginatedList<UserDto>>
{
    public async Task<ApiResult<PaginatedList<UserDto>>> Handle(UserSearchQuery request, CancellationToken cancellationToken)
    {
        var query = context.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(request.FName))
            query = query.Where(x => x.FName.Contains(request.FName));

        if (!string.IsNullOrEmpty(request.LName))
            query = query.Where(x => x.LName.Contains(request.LName));

        if (!string.IsNullOrEmpty(request.PhoneNumber))
            query = query.Where(x => x.PhoneNumber.Contains(request.PhoneNumber));

        if (request.Status is not null)
            query = query.Where(x => x.Status == request.Status);

        var data = await query
            .ProjectToType<UserDto>()
            .ApplyPageBasedPaginationAsync(request, cancellationToken);

        return ApiResult<PaginatedList<UserDto>>.Success(data);
    }
}