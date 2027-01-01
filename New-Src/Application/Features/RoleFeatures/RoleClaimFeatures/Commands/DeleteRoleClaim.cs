using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Utils.CustomAttributes;

namespace Application.Features.RoleFeatures.RoleClaimFeatures.Commands;

public class DeleteRoleClaimCommand : IBaseRequest
{
    [RequiredFa, DisplayName("آیدی")]
    public int Id { get; set; }
}

internal class DeleteRoleClaimHandler(IApplicationDbContext context) : IBaseHandler<DeleteRoleClaimCommand>
{
    public async Task<ApiResult> Handle(DeleteRoleClaimCommand request, CancellationToken cancellationToken)
    {
        var claim = await context.RoleClaims.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (claim is null)
            return ApiResult.NotFound("کلیم");

        context.RoleClaims.Remove(claim);

        var res = await context.SaveChangesAsync(cancellationToken);

        return (res > 0).ToApiResult();
    }
}