using Core.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Infrastructure.Security.Authorization;

public class OrganizationScopeRequirement(params OrganizationType[] allowedTypes) : IAuthorizationRequirement
{
    public OrganizationType[] AllowedTypes { get; } = allowedTypes;
}

