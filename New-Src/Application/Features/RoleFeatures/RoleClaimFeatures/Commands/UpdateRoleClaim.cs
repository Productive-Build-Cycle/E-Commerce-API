using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Application.Features.RoleFeatures.RoleClaimFeatures.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.RoleFeatures.RoleClaimFeatures.Commands;

public class UpdateRoleClaimCommand : RoleClaimDto, IBaseRequest
{
    [RequiredFa, DisplayName("آیدی")]
    public int Id { get; set; }
}

internal class UpdateRoleClaimHandler(IApplicationDbContext context) : IBaseHandler<UpdateRoleClaimCommand>
{
    public async Task<ApiResult> Handle(UpdateRoleClaimCommand request, CancellationToken cancellationToken)
    {
        var claim = await context.RoleClaims.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
        if (claim is null)
            return ApiResult.NotFound("کلیم");
        claim.Type = request.Type;
        claim.Value = request.Value;
        var res = await context.SaveChangesAsync(cancellationToken);
        return (res > 0).ToApiResult();
    }
}
