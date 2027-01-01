using Core.Enums;
using Core.Interfaces;

namespace Core.Entities.Organ;

public class OrganizationMember : BaseEntity<long>, IAuditableEntity
{
    public long OrganizationId { get; set; }
    public long UserId { get; set; }
    public OrganizationRole Role { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; }
    public DateTime LastUpdateDate { get; set; }

    public Organization Organization { get; set; }
}
