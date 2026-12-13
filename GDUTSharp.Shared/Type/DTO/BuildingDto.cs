namespace GDUTSharp.Shared.Type.DTO;

#pragma warning disable IDE1006 // Naming Styles

// 摘要：
// {
//   "code": 0,
//   "data": [
//     {
//       "jzwbh": "",
//       "jzwdm": "",
//       "jzwmc": "",
//       "szxqdm": "",
//       "xqmc": ""
//     },
//     {
//       "jzwbh": "",
// ...

public class BuildingDtoCollection
{
    public List<BuildingDto> data { get; set; } = [];

    public static implicit operator List<Building>(BuildingDtoCollection? collection) => collection is null ? [] : [.. collection.data];
}

public class BuildingDto
{
    public string xqmc { get; set; } = string.Empty;
    public string jzwdm { get; set; } = string.Empty;
    public string jzwmc { get; set; } = string.Empty;

    public static implicit operator Building(BuildingDto dto)
    {
        Building r = new()
        {
            Campus = dto.xqmc,
            Id = dto.jzwdm,
            Name = dto.jzwmc
        };
        return r;
    }
}

#pragma warning restore IDE1006 // Naming Styles
