using Core.Enums;

namespace Application.Common.Models;

public record UserOrgCacheModel(long OrganizationId, OrganizationType Type, OrganizationRole Role, bool IsActive);

