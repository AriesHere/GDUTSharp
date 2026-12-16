using System.Text.Json.Serialization;
using GDUTSharp.Shared.Json;

namespace GDUTSharp.Shared.Type.DTO;

#pragma warning disable IDE1006 // Naming Styles

public class CourseScoreDetailDtoCollection : DtoCollectionBase<CourseScoreDetail, CourseScoreDetailDto>
{
    public override List<CourseScoreDetail> Convert() => [.. this];
}

public class CourseScoreDetailDto
{
    /// <summary>课程名称</summary>
    public string kcmc { get; set; } = string.Empty;

    /// <summary>成绩代码</summary>
    public string cjdm { get; set; } = string.Empty;

    /// <summary>总成绩</summary>
    [JsonConverter(typeof(StringToDecimalConverter))]
    public decimal zcj { get; set; }

    /// <summary>平时成绩</summary>
    [JsonConverter(typeof(StringToDecimalConverter))]
    public decimal cj1 { get; set; }

    /// <summary>实验成绩</summary>
    [JsonConverter(typeof(StringToDecimalConverter))]
    public decimal cj2 { get; set; }

    /// <summary>期中成绩</summary>
    [JsonConverter(typeof(StringToDecimalConverter))]
    public decimal cj3 { get; set; }

    /// <summary>期末成绩</summary>
    [JsonConverter(typeof(StringToDecimalConverter))]
    public decimal cj4 { get; set; }

    /// <summary>平时成绩权重</summary>
    [JsonConverter(typeof(StringToDecimalConverter))]
    public decimal bl1 { get; set; }

    /// <summary>实验成绩权重</summary>
    [JsonConverter(typeof(StringToDecimalConverter))]
    public decimal bl2 { get; set; }

    /// <summary>期中成绩权重</summary>
    [JsonConverter(typeof(StringToDecimalConverter))]
    public decimal bl3 { get; set; }

    /// <summary>期末成绩权重</summary>
    [JsonConverter(typeof(StringToDecimalConverter))]
    public decimal bl4 { get; set; }

    public static implicit operator CourseScoreDetail(CourseScoreDetailDto dto)
    {
        return new()
        {
            Name = dto.kcmc,
            ScoreCode = dto.cjdm,
            TotalScore = dto.zcj,
            UsualScore = dto.cj1,
            LabScore = dto.cj2,
            MidtermScore = dto.cj3,
            FinalScore = dto.cj4,
            UsualWeight = dto.bl1,
            LabWeight = dto.bl2,
            MidtermWeight = dto.bl3,
            FinalWeight = dto.bl4
        };
    }
}

#pragma warning restore IDE1006 // Naming Styles
