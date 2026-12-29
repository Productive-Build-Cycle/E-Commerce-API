using Application.Common.Interfaces;
using Application.Common.Interfaces.Generals;
using Application.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.UsersFeature.ClaimManagement.Commands;

public class UpdateUserClaimCommand : IBaseRequest
{
    public int Id { get; set; }
    public string Type { get; set; }
    public string Value { get; set; }
}

internal class UpdateUserClaimHandler(IApplicationDbContext context) : IBaseHandler<UpdateUserClaimCommand>
{
    public async Task<ApiResult> Handle(UpdateUserClaimCommand request, CancellationToken cancellationToken)
    {
        var claim = await context.UserClaims.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if (claim is null)
            return ApiResult.NotFound("کلیم");

        claim.ClaimType = request.Type;
        claim.ClaimValue = request.Value;

        var res = await context.SaveChangesAsync(cancellationToken);

        return (res > 0).ToApiResult();
    }
}