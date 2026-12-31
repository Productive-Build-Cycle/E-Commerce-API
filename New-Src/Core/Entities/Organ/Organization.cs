using Core.Enums;
using Core.Interfaces;

namespace Core.Entities.Organ;

public class Organization : BaseEntity<long>, IAuditableEntity
{
    private readonly List<OrganizationMember> _members = [];

    public string Name { get; set; }
    public OrganizationType Type { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; }
    public DateTime LastUpdateDate { get; set; }

    // Private-backed collection to prevent external mutation of membership list
    public IReadOnlyCollection<OrganizationMember> Members => _members.AsReadOnly();
}
