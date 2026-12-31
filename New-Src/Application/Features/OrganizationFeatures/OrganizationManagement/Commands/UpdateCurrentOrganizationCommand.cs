using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.OrganizationFeatures.OrganizationManagement.Models;
using Aurora.Cache.Services;
using Aurora.Jwt.Helpers;
using Core.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.OrganizationFeatures.OrganizationManagement.Commands;

public class UpdateCurrentOrganizationCommand : UpdateOrganizationIm, IRequest<ApiResult<bool>>;

public class UpdateCurrentOrganizationCommandHandler(
    IApplicationDbContext dbContext,
    ICacheService cacheService,
    IHttpContextAccessor httpContextAccessor)
    : IRequestHandler<UpdateCurrentOrganizationCommand, ApiResult<bool>>
{
    public async Task<ApiResult<bool>> Handle(
        UpdateCurrentOrganizationCommand request,
        CancellationToken cancellationToken)
    {
        var orgId = httpContextAccessor.GetOrganizationId();
        var userId = httpContextAccessor.GetUserId<long>();

        if (orgId <= 0)
            return ApiResult<bool>.Fail("Invalid or missing X-Organization-Id header.", 400);

        if (userId <= 0)
            return ApiResult<bool>.Fail("Unauthorized.", 401);

        var membership = await dbContext.OrganizationMembers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                m => m.OrganizationId == orgId && m.UserId == userId && m.IsActive && m.Organization.IsActive,
                cancellationToken);

        if (membership is null || membership.Role is not (OrganizationRole.Owner or OrganizationRole.Admin))
            return ApiResult<bool>.Fail("Only organization owners or admins can update organization details.", 403);

        var organization = await dbContext.Organizations
            .FirstOrDefaultAsync(o => o.Id == orgId && o.IsActive, cancellationToken);

        if (organization is null)
            return ApiResult<bool>.NotFound("Organization");

        organization.Name = request.Name.Trim();
        organization.LastUpdateDate = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);
        await cacheService.RemoveAsync($"user_orgs:{userId}", cancellationToken);

        return ApiResult<bool>.Success(true);
    }
}
