using Application.Common.Interfaces;
using Application.Common.Models;
using Aurora.Cache.Services;
using Aurora.Jwt.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Security.Authorization;

public class OrganizationScopeHandler(
    ICacheService cacheService,
    IApplicationDbContext dbContext,
    IHttpContextAccessor httpContextAccessor)
    : AuthorizationHandler<OrganizationScopeRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrganizationScopeRequirement requirement)
    {
        var httpContext = httpContextAccessor.HttpContext;
        var userId = httpContext.GetUserId<long>();
        var orgId = httpContext.GetOrganizationId();

        if (userId <= 0 || orgId <= 0)
            return;

        var userOrgs = await cacheService.GetOrSetAsync(
            $"user_orgs:{userId}",
            async () => await dbContext.OrganizationMembers
                .AsNoTracking()
                .Where(m => m.UserId == userId && m.IsActive && m.Organization.IsActive)
                .Select(m => new UserOrgCacheModel(
                    m.OrganizationId,
                    m.Organization.Type,
                    m.Role,
                    m.IsActive && m.Organization.IsActive))
                .ToListAsync(),
            TimeSpan.FromMinutes(15));

        var matchedOrg = userOrgs?.FirstOrDefault(o => o.OrganizationId == orgId && o.IsActive);
        if (matchedOrg is null || !requirement.AllowedTypes.Contains(matchedOrg.Type))
            return;

        context.Succeed(requirement);
    }
}
