using GDUTSharp.Shared.Type;
using Ical.Net.CalendarComponents;

namespace GDUTSharp.Extra.Types;

// TODO: 分类，自定义内容
public sealed class ICalConvertOptions<T>
{
    public SessionCollection Sessions = SessionCollection.Default;

    /// <summary>是否在 <see cref="Sessions"/> 连续时自动合并时间</summary>
    public bool IsMergeIfContinuous = true;

    /// <summary>首周星期一的日期</summary>
    /// <remarks>如果为 null，请确保数据中的 Date 一定为有效值</remarks>
    public DateOnly? StartDate = null;

    public List<string> Categories = [];

    #region Description

    /// <summary>设置 <see cref="RecurringComponent.Description"/></summary>
    public Func<T, string> GetDescriptionFunc { get; set; } = GetDescription;

    /// <summary><see cref="GetDescriptionFunc"/> 的默认实现</summary>
    public static string GetDescription(T item) => item switch
    {
        Lesson lesson => $"""
            周次：{lesson.Week}
            简介：{lesson.Profile}
            """,
        ExamSchedule schedule => $"""
            课程名称：{schedule.Name}
            地点：{schedule.Campus} {schedule.Location}
            监考老师：{string.Join(",", schedule.Teachers)}
            考试类别：{schedule.ExamType}
            安排类型：{schedule.ScheduleType}
            考试形式：{schedule.Format switch {
                ExamFormat.ClosedBook => "闭卷",
                ExamFormat.OpenBook => "开卷",
                _ => $"未知数据 {schedule.Format}"
            }}
            试卷编号：{schedule.ExamPaperNumber}
            """,
        _ => throw new NotImplementedException(),
    };

    #endregion

    #region Alarm

    /// <summary>
    /// 通过传入的类来设置提醒，如果返回 null，则使用默认提醒（即 <see cref="Alarm"/>）
    /// </summary>
    public event Func<T, Alarm?>? SetAlarmFunc;

    /// <summary>默认提醒</summary>
    public Alarm? Alarm = null;

    /// <summary>是否逆序遍历</summary>
    public bool IsReverseOrder = false;

    /// <remarks>仅在转换时调用</remarks>
    public Alarm? GetAlarm(T source)
    {
        if (SetAlarmFunc is not null)
        {
            Alarm? result = null;
            foreach (var item in SetAlarmFunc.GetInvocationList())
            {
                if ((item as Func<T, Alarm?>)?.Invoke(source) is { } r)
                {
                    result = r;
                }
            }
            return result ?? Alarm;
        }
        return Alarm;
    }

    #endregion
}
