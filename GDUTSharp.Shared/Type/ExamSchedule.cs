using GDUTSharp.Shared.Attributes;

namespace GDUTSharp.Shared.Type;

[OverrideToString]
public partial class ExamSchedule
{
    /// <summary>监考老师</summary>
    public List<string> Teachers { get; set; } = [];

    /// <summary>考试日期</summary>
    public DateOnly Date { get; set; } = DateOnly.MinValue;

    public int Week { get; set; } = 0;

    public int DayOfWeek { get; set; } = 0;

    /// <summary>占用节次</summary>
    public List<int> Sessions { get; set; } = [];

    public TimeOnly StartTime { get; set; } = TimeOnly.MinValue;

    public TimeOnly EndTime { get; set; } = TimeOnly.MinValue;

    /// <summary>考试类别</summary>
    public string ExamType { get; set; } = string.Empty;

    /// <summary>校区</summary>
    public string Campus { get; set; } = string.Empty;

    /// <summary>安排类型</summary>
    public string ScheduleType { get; set; } = string.Empty;

    /// <summary>课程名称</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>试卷编号</summary>
    public string ExamPaperNumber { get; set; } = string.Empty;

    /// <summary>考试形式</summary>
    public ExamFormat Format { get; set; }

    /// <summary>考场</summary>
    public string Location { get; set; } = string.Empty;
}

public enum ExamFormat
{
    /// <summary>闭卷考试</summary>
    ClosedBook = 0,

    /// <summary>开卷考试</summary>
    OpenBook = 1,
}
