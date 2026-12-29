using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using Utils.CustomAttributes;

namespace Application.Features.UsersFeature.ClaimManagement.Commands;

public class DeleteUserClaimCommand : IBaseRequest
{
    [RequiredFa, DisplayName("آیدی")]
    public int Id { get; set; }
}

internal class DeleteUserClaimHandler(IApplicationDbContext context) : IBaseHandler<DeleteUserClaimCommand>
{
    public async Task<ApiResult> Handle(DeleteUserClaimCommand request, CancellationToken cancellationToken)
    {
        var claim = await context.UserClaims.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (claim is null)
            return ApiResult.NotFound("کلیم");

        context.UserClaims.Remove(claim);
        var res = await context.SaveChangesAsync(cancellationToken);

        return (res > 0).ToApiResult();
    }
}