using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Features.RoleFeatures.RoleClaimFeatures.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.RoleFeatures.RoleClaimFeatures.Queries;

public class GetRoleClaimsQuery : IBaseRequest<IEnumerable<RoleClaimDto>>
{
    [RequiredFa, DisplayName("آیدی نقش")]
    public int RoleId { get; set; }
}

internal class GetRoleClaimsHandler(IApplicationDbContext context) : IBaseHandler<GetRoleClaimsQuery, IEnumerable<RoleClaimDto>>
{
    public async Task<ApiResult<IEnumerable<RoleClaimDto>>> Handle(GetRoleClaimsQuery request, CancellationToken cancellationToken)
    {
        var claims = await context.RoleClaims
            .AsNoTracking()
            .Where(x => x.RoleId == request.RoleId)
            .ProjectToType<RoleClaimDto>()
            .ToListAsync(cancellationToken);
        return ApiResult<IEnumerable<RoleClaimDto>>.Success(claims);
    }
}