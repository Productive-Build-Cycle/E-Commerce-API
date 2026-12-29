using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Features.UsersFeature.ClaimManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.UsersFeature.ClaimManagement.Queries;

public class GetUserClaimsQuery : IBaseRequest<IEnumerable<UserClaimDto>>
{
    [RequiredFa, DisplayName("کاربر")]
    public long UserId { get; set; }
}

internal class GetUserClaimsHandler(IApplicationDbContext context)
    : IBaseHandler<GetUserClaimsQuery, IEnumerable<UserClaimDto>>
{
    public async Task<ApiResult<IEnumerable<UserClaimDto>>> Handle(GetUserClaimsQuery request, CancellationToken cancellationToken)
    {
        var claims = await context.UserClaims.AsNoTracking()
            .Where(x => x.UserId == request.UserId)
            .Select(x => new UserClaimDto
            {
                Id = x.Id,
                Type = x.ClaimType,
                Value = x.ClaimValue
            })
            .ToListAsync(cancellationToken);

        return ApiResult<IEnumerable<UserClaimDto>>.Success(claims);
    }
}