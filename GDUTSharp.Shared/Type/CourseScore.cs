using GDUTSharp.Shared.Attributes;

namespace GDUTSharp.Shared.Type;

/// <summary>课程成绩</summary>
/// <remarks>
/// 若尚未在教学服务系统中完成教师评价，则 <see cref="ScoreCode"/> 为空且 <see cref="Score"/> 
/// 和 <see cref="Gp"/> 为 -1。仅完成教师评价后才会有具体成绩，且 <see cref="ScoreCode"/> 有值<br/>
/// 不过即使未完成教师评价，仍可以通过 <see cref="GDUTSharp.Shared.Type.CourseScoreDetail"/>
/// 看到具体成绩和有效的 <see cref="ScoreCode"/>。
/// </remarks>
[OverrideToString]
public partial class CourseScore
{
    /// <summary>课程分类</summary>
    /// <remarks>即"自然科学与工程技术类"等</remarks>
    public string Category { get; set; } = string.Empty;

    /// <summary>学年学期</summary>
    public Term Term { get; set; } = new();

    /// <summary>课程大类</summary>
    /// <remarks>即"专业基础课"等</remarks>
    public string Type { get; set; } = string.Empty;

    /// <summary>成绩代码</summary>
    /// <remarks>推测是成绩的唯一标识</remarks>
    public string ScoreCode { get; set; } = string.Empty;

    /// <summary>绩点</summary>
    public decimal Gp { get; set; } = -1;

    /// <summary>课程名称</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>分数</summary>
    public decimal Score { get; set; } = -1;

    /// <summary>考试性质</summary>
    public string ExamType { get; set; } = string.Empty;

    /// <summary>学分</summary>
    public decimal Credit { get; set; }

    /// <summary>学时</summary>
    public int ClassHour { get; set; }

    /// <summary>修读方式</summary>
    public string StudyMode { get; set; } = string.Empty;

    /// <summary>成绩方式</summary>
    /// <remarks>TODO: 只见过百分制，不知道是否存在其它方式。如果存在，注意修改 <see cref="Score"/> 的类型</remarks>
    public string GradeScale { get; set; } = string.Empty;
}
