using Core.Enums;
using Microsoft.AspNetCore.Authorization;

namespace Api.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class AutoPermissionAttribute : Attribute, IAuthorizeData
{
    public const string PolicyName = "DynamicPermission";

    public string? Policy { get; set; }
    public string? Roles { get; set; }
    public string? AuthenticationSchemes { get; set; } = "Bearer";

    public AutoPermissionAttribute()
    {
        Policy = PolicyName;
    }

    public AutoPermissionAttribute(bool allRoles)
    {
        if (!allRoles)
            Policy = PolicyName;
    }

    public AutoPermissionAttribute(params OrganizationType[] allowedOrgTypes)
    {
        Policy = allowedOrgTypes is { Length: > 0 }
            ? $"{PolicyName},OrgScope:{string.Join("|", allowedOrgTypes)}"
            : PolicyName;
    }
}
