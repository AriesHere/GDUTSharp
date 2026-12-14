using GDUTSharp.Shared.Attributes;

namespace GDUTSharp.Shared.Type;

[OverrideToString]
public partial class Classroom
{
    public string Name { get; set; } = string.Empty;

    /// <summary>可容纳人数</summary>
    public int Capacity { get; set; }
}
