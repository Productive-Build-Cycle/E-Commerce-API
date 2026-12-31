using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Features.OrganizationFeatures.OrganizationManagement.Models;
using Aurora.Cache.Services;
using Aurora.Jwt.Helpers;
using Core.Entities;
using Core.Entities.Organ;
using Core.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Features.OrganizationFeatures.OrganizationManagement.Commands;

public class RegisterOrganizationCommand : RegisterOrganizationIm, IRequest<ApiResult<long>>;

public class RegisterOrganizationCommandHandler(
    IApplicationDbContext dbContext,
    IHttpContextAccessor httpContextAccessor,
    ICacheService cacheService)
    : IRequestHandler<RegisterOrganizationCommand, ApiResult<long>>
{
    public async Task<ApiResult<long>> Handle(
        RegisterOrganizationCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 200)
            return ApiResult<long>.Fail("Organization name is required and must not exceed 200 characters.");

        if (!Enum.IsDefined(request.Type))
            return ApiResult<long>.Fail("Invalid organization type.");

        var userId = httpContextAccessor.GetUserId<long>();
        if (userId <= 0)
            return ApiResult<long>.Fail("Unauthorized.", 401);

        var now = DateTime.UtcNow;
        var organization = new Organization
        {
            Name = request.Name.Trim(),
            Type = request.Type,
            IsActive = true,
            CreatedDate = now,
            LastUpdateDate = now
        };

        dbContext.Organizations.Add(organization);
        await dbContext.SaveChangesAsync(cancellationToken);

        var member = new OrganizationMember
        {
            OrganizationId = organization.Id,
            UserId = userId,
            Role = OrganizationRole.Owner,
            IsActive = true,
            CreatedDate = now,
            LastUpdateDate = now
        };

        dbContext.OrganizationMembers.Add(member);
        await dbContext.SaveChangesAsync(cancellationToken);

        await cacheService.RemoveAsync($"user_orgs:{userId}", cancellationToken);

        return ApiResult<long>.Success(organization.Id);
    }
}

