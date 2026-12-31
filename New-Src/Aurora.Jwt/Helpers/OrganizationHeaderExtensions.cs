using Microsoft.AspNetCore.Http;

namespace Aurora.Jwt.Helpers;

public static class OrganizationHeaderExtensions
{
    private const string OrganizationHeaderName = "X-Organization-Id";

    public static long GetOrganizationId(this HttpContext? context)
    {
        if (context is null || !context.Request.Headers.TryGetValue(OrganizationHeaderName, out var values))
            return 0;

        return long.TryParse(values.FirstOrDefault(), out var orgId) && orgId > 0 ? orgId : 0;
    }

    public static long GetOrganizationId(this IHttpContextAccessor? accessor)
        => accessor?.HttpContext?.GetOrganizationId() ?? 0;
}

