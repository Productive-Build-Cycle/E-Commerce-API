using Application.Common.Helpers;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Common.Models.Pagination;
using Application.Features.AuthFeature.SessionManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.AuthFeature.SessionManagement.Queries;

public class SessionSearchQuery : SessionIm, IBaseRequest<PaginatedList<SessionDto>>;

internal class SessionSearchHandler(IApplicationDbContext context)
    : IBaseHandler<SessionSearchQuery, PaginatedList<SessionDto>>
{
    public async Task<ApiResult<PaginatedList<SessionDto>>> Handle(SessionSearchQuery request, CancellationToken cancellationToken)
    {
        var userQuery = context.Users.AsNoTracking();

        if (request.UserId is not null)
            userQuery = userQuery.Where(x => x.Id == request.UserId);

        if (!string.IsNullOrEmpty(request.UserFName))
            userQuery = userQuery.Where(x => x.FName.Contains(request.UserFName));

        if (!string.IsNullOrEmpty(request.UserLName))
            userQuery = userQuery.Where(x => x.LName.Contains(request.UserLName));

        var sessionQuery = context.Sessions
            .AsNoTracking()
            .Where(x => x.ExpireDate >= DateTime.UtcNow && !x.IsRevoked);

        if (request.FromDate is not null)
            sessionQuery = sessionQuery.Where(x => x.CreatedDate >= request.FromDate);

        if (request.ToDate is not null)
            sessionQuery = sessionQuery.Where(x => x.CreatedDate <= request.ToDate);

        var sessions = await (
            from u in userQuery
            join s in sessionQuery on u.Id equals s.UserId
            select new SessionDto
            {
                Id = s.Id,
                CreateDate = s.CreatedDate,
                DeviceName = s.DeviceName,
                ExpireDate = s.ExpireDate,
                IsRevoked = s.IsRevoked,
                UserFName = u.FName,
                UserLName = u.LName
            }
        ).ApplyPageBasedPaginationAsync(request, cancellationToken);

        return ApiResult<PaginatedList<SessionDto>>.Success(sessions);
    }
}