using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.OrganizationFeatures.OrganizationManagement.Models;
using Aurora.Jwt.Helpers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.OrganizationFeatures.OrganizationManagement.Queries;

public record GetCurrentOrganizationQuery : IRequest<ApiResult<CurrentOrganizationDto>>;

public class GetCurrentOrganizationQueryHandler(
    IApplicationDbContext dbContext,
    IHttpContextAccessor httpContextAccessor)
    : IRequestHandler<GetCurrentOrganizationQuery, ApiResult<CurrentOrganizationDto>>
{
    public async Task<ApiResult<CurrentOrganizationDto>> Handle(
        GetCurrentOrganizationQuery request,
        CancellationToken cancellationToken)
    {
        var orgId = httpContextAccessor.GetOrganizationId();
        var userId = httpContextAccessor.GetUserId<long>();

        if (orgId <= 0)
            return ApiResult<CurrentOrganizationDto>.Fail("Invalid or missing X-Organization-Id header.", 400);

        var organization = await dbContext.OrganizationMembers
            .AsNoTracking()
            .Where(m => m.OrganizationId == orgId && m.UserId == userId && m.IsActive && m.Organization.IsActive)
            .Select(m => new CurrentOrganizationDto(
                m.Organization.Id,
                m.Organization.Name,
                m.Organization.Type,
                m.Role,
                m.Organization.CreatedDate))
            .FirstOrDefaultAsync(cancellationToken);

        return organization is null
            ? ApiResult<CurrentOrganizationDto>.NotFound("Organization")
            : ApiResult<CurrentOrganizationDto>.Success(organization);
    }
}
