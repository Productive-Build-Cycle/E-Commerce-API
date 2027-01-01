using System.ComponentModel;

namespace Core.Enums;

public enum OrganizationType
{
    [Description("Supplier")]
    Supplier = 1,

    [Description("Retailer")]
    Retailer = 2
}
