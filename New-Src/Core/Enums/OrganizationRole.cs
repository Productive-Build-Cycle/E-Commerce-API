using System.ComponentModel;

namespace Core.Enums;

public enum OrganizationRole
{
    [Description("Owner")]
    Owner = 1,

    [Description("Admin")]
    Admin = 2,

    [Description("Member")]
    Member = 3
}
