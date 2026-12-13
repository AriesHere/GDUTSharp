using GDUTSharp.Shared.Attributes;

namespace GDUTSharp.Shared.Type;

[OverrideToString]
public partial class Building
{
    public string Campus { get; set; } = string.Empty;

    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}
