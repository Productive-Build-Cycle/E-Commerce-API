namespace Utils.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class ExcelColumnAttribute(string title, int order = 0) : Attribute
{
    public string Title { get; } = title;
    public int Order { get; } = order;
}