using GDUTSharp.Shared.Attributes;

namespace GDUTSharp.Shared.Type;

[OverrideToString]
public partial class CourseScoreDetail
{
    /// <summary>课程名称</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>成绩代码</summary>
    public string ScoreCode { get; set; } = string.Empty;

    /// <summary>总成绩</summary>
    public decimal TotalScore { get; set; }

    /// <summary>平时成绩</summary>
    public decimal UsualScore { get; set; }

    /// <summary>实验成绩</summary>
    public decimal LabScore { get; set; }
    
    /// <summary>期中成绩</summary>
    public decimal MidtermScore { get; set; }
    
    /// <summary>期末成绩</summary>
    public decimal FinalScore { get; set; }

    /// <summary>平时成绩权重</summary>
    /// <remarks>百分比，整数，如 30 表示 30%</remarks>
    public decimal UsualWeight { get; set; }
    
    /// <summary>实验成绩权重</summary>
    /// <remarks>百分比，整数，如 30 表示 30%</remarks>
    public decimal LabWeight { get; set; }
    
    /// <summary>期中成绩权重</summary>
    /// <remarks>百分比，整数，如 30 表示 30%</remarks>
    public decimal MidtermWeight { get; set; }
    
    /// <summary>期末成绩权重</summary>
    /// <remarks>百分比，整数，如 30 表示 30%</remarks>
    public decimal FinalWeight { get; set; }
}
