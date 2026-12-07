using GDUTSharp.Shared.Attributes;

namespace GDUTSharp.Shared.Type;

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
    /// <remarks>推测是成绩的唯一标识，若为空，可能在教学服务系统中尚未显示具体成绩，此时 <see cref="Score"/> 和 <see cref="Gp"/> 为 -1</remarks>
    public string ScoreCode { get; set; } = string.Empty;

    /// <summary>绩点</summary>
    /// <remarks>若为 -1，表示系统中尚未显示具体成绩</remarks>
    public float Gp { get; set; } = -1;

    /// <summary>课程名称</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>分数</summary>
    /// <remarks>若为 -1，表示系统中尚未显示具体成绩</remarks>
    public int Score { get; set; } = -1;

    /// <summary>考试性质</summary>
    public string ExamType { get; set; } = string.Empty;

    /// <summary>学分</summary>
    public float Credit { get; set; }

    /// <summary>学时</summary>
    public int ClassHour { get; set; }

    /// <summary>修读方式</summary>
    public string StudyMode { get; set; } = string.Empty;

    /// <summary>成绩方式</summary>
    /// <remarks>TODO: 只见过百分制，不知道是否存在其它方式。如果存在，注意修改 <see cref="Score"/> 的类型</remarks>
    public string GradeScale { get; set; } = string.Empty;
}
