using Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Infrastructure.Security.Authorization;

public class OrganizationScopePolicyProvider(IOptions<AuthorizationOptions> options)
    : IAuthorizationPolicyProvider
{
    private const string OrgScopePrefix = "OrgScope:";
    private const string DynamicPermissionPolicyName = "DynamicPermission";
    private readonly DefaultAuthorizationPolicyProvider _fallbackPolicyProvider = new(options);

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
        => _fallbackPolicyProvider.GetDefaultPolicyAsync();

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
        => _fallbackPolicyProvider.GetFallbackPolicyAsync();

    public async Task<AuthorizationPolicy> GetPolicyAsync(string policyName)
    {
        var hasDynamicPermission = policyName.Contains(DynamicPermissionPolicyName, StringComparison.OrdinalIgnoreCase);
        var hasOrgScope = policyName.Contains(OrgScopePrefix, StringComparison.OrdinalIgnoreCase);

        if (!hasDynamicPermission && !hasOrgScope)
            return await _fallbackPolicyProvider.GetPolicyAsync(policyName);

        var policyBuilder = new AuthorizationPolicyBuilder("Bearer");
        policyBuilder.RequireAuthenticatedUser();

        if (hasDynamicPermission)
            policyBuilder.AddRequirements(new DynamicPermissionRequirement());

        if (hasOrgScope)
        {
            var segments = policyName.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var segment in segments)
            {
                if (!segment.StartsWith(OrgScopePrefix, StringComparison.OrdinalIgnoreCase))
                    continue;

                var rawTypes = segment[OrgScopePrefix.Length..].Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                var parsedTypes = rawTypes
                    .Select(t => Enum.TryParse<OrganizationType>(t, ignoreCase: true, out var parsed) ? parsed : (OrganizationType?)null)
                    .Where(t => t.HasValue)
                    .Select(t => t!.Value)
                    .ToArray();

                if (parsedTypes.Length > 0)
                    policyBuilder.AddRequirements(new OrganizationScopeRequirement(parsedTypes));
            }
        }

        return policyBuilder.Build();
    }
}
