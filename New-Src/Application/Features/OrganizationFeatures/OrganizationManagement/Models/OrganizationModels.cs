using Core.Enums;
using Utils.CustomAttributes;

namespace Application.Features.OrganizationFeatures.OrganizationManagement.Models;

public class RegisterOrganizationIm
{
    [RequiredFa]
    [MaxLengthFa(200)]
    public string Name { get; set; } = string.Empty;

    [RequiredFa]
    public OrganizationType Type { get; set; }
}

public record OrganizationDto(long Id, string Name, OrganizationType Type, OrganizationRole Role);

public class UpdateOrganizationIm
{
    [RequiredFa]
    [MaxLengthFa(200)]
    public string Name { get; set; } = string.Empty;
}

public record CurrentOrganizationDto(long Id, string Name, OrganizationType Type, OrganizationRole MyRole, DateTime CreatedDate);

