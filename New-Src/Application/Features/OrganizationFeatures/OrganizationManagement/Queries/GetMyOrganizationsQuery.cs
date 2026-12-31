using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.OrganizationFeatures.OrganizationManagement.Models;
using Aurora.Jwt.Helpers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.OrganizationFeatures.OrganizationManagement.Queries;

public record GetMyOrganizationsQuery : IRequest<ApiResult<List<OrganizationDto>>>;

public class GetMyOrganizationsQueryHandler(
    IApplicationDbContext dbContext,
    IHttpContextAccessor httpContextAccessor)
    : IRequestHandler<GetMyOrganizationsQuery, ApiResult<List<OrganizationDto>>>
{
    public async Task<ApiResult<List<OrganizationDto>>> Handle(
        GetMyOrganizationsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = httpContextAccessor.GetUserId<long>();
        if (userId <= 0)
            return ApiResult<List<OrganizationDto>>.Fail("Unauthorized.", 401);

        var organizations = await dbContext.OrganizationMembers
            .AsNoTracking()
            .Where(m => m.UserId == userId && m.IsActive && m.Organization.IsActive)
            .Select(m => new OrganizationDto(
                m.Organization.Id,
                m.Organization.Name,
                m.Organization.Type,
                m.Role))
            .ToListAsync(cancellationToken);

        return ApiResult<List<OrganizationDto>>.Success(organizations);
    }
}

