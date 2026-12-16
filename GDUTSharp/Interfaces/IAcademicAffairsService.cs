using System.Net;
using GDUTSharp.Shared.Type;

namespace GDUTSharp.Interfaces;

/// <summary>教学服务系统</summary>
/// <remarks>
/// 登录概述
/// <para>
/// 登录方式通过 <see cref="Login"/> 的参数 <see cref="LoginType"/> 来确定<br/>
/// 通过统一认证中心认证服务登录：直接调用 <see cref="Login"/>，传入统一认证中心的学号和密码即可。<b>注意：</b>
/// 如果统一认证中心触发了验证码验证，则必定登录失败，返回 false。此时需要通过 <see cref="IAuthService.SubmitCaptcha"/>
/// 进行验证码验证后再调用 <see cref="Login"/>，详见 <see cref="IAuthService"/> 的文档。<br/>
/// 通过教学服务系统本身的认证服务登录：先调用 <see cref="GetCaptcha"/> 获取图片验证码，将学号、教学服务系统密码
/// 和验证码填入 <see cref="LoginInfo.Captcha"/> 后调用 <see cref="Login"/>
/// </para>
/// 重置密码概述
/// <para>
/// 找回密码步骤：
/// <list type="number">
///     <item>重置密码</item>
///     <item>用重置后的密码登录</item>
///     <item>修改为自己想要的密码</item>
/// </list>
/// <b>注：由于教学服务系统未展示重置密码界面，此库中的功能仅用于辅助找回密码，仅能完成上述步骤中的第一步，后续步骤需要在
/// 浏览器中自行完成</b><br/>
/// 首先调用 <see cref="GetCaptcha"/> 获取图形验证码，调用 <see cref="GetResetPWVertificationCode"/> 发送短信
/// 验证码到绑定的手机号码上，然后将刚才这两个验证码作为部分参数传递给 <see cref="ResetPassword"/> 完成密码重置，获取
/// 到的六位数密码后即可登录教学服务系统，完成后续找回密码步骤。<br/>
/// </para>
/// </remarks>
public interface IAcademicAffairsService
{
    /// <returns>JFIF 格式</returns>
    public Task<byte[]?> GetCaptcha(CancellationToken token = default);

    public Task<bool> Login(
        CookieContainer cookies,
        LoginInfo? loginInfo = null,
        LoginType loginType = LoginType.AuthServer,
        CancellationToken token = default);

    /// <summary>发送验证码（用于找回密码）</summary>
    /// <remarks>
    /// 建议对同一学号或手机号码在五分钟内只调用一次<br/>
    /// 除了<see cref="GetResetPWVertificationCodeResult.Success"/>外，其他返回值都应该视为错误
    /// </remarks>
    /// <returns>若学号或手机号码输入有误或执行时抛出异常，返回 false，否则返回 true 且目标手机号码将会收到验证码</returns>
    public Task<GetResetPWVertificationCodeResult> GetResetPWVertificationCode(
        string studentId,
        string phoneNumber,
        CancellationToken token = default);

    /// <summary>找回密码</summary>
    /// <remarks>
    /// <paramref name="verificationCode"/> 需通过 <see cref="GetResetPWVertificationCode"/> 获取<br/>
    /// <paramref name="captcha"/> 需通过 <see cref="GetCaptcha"/> 获取
    /// </remarks>
    /// <returns>若重置成功，返回六位数密码；否则返回 null</returns>
    public Task<string?> ResetPassword(
        string studentId,
        string phoneNumber,
        string verificationCode,
        string captcha,
        CancellationToken token = default);

    /// <summary>学期信息</summary>
    public Task<Term?> GetTerm(CookieContainer cookies, CancellationToken token = default);

    /// <summary>课表信息</summary>
    /// <remarks><paramref name="week"/> 为 null 时获取的是对应学期的所有课程</remarks>
    public Task<List<Lesson>?> GetLessons(CookieContainer cookies, Term term, int? week = null, CancellationToken token = default);

    /// <summary>考试安排信息</summary>
    public Task<List<ExamSchedule>?> GetExamSchedule(CookieContainer cookies, Term term, CancellationToken token = default);

    /// <summary>课程成绩信息</summary>
    /// <remarks><paramref name="term"/> 为 null 时获取的是所有课程成绩</remarks>
    public Task<List<CourseScore>?> GetCourseScore(CookieContainer cookies, Term? term = null, CancellationToken token = default);

    /// <summary>课程成绩详情</summary>
    /// <remarks><paramref name="term"/> 为 null 时获取的是所有课程成绩详情</remarks>
    public Task<List<CourseScoreDetail>?> GetCourseScoreDetail(CookieContainer cookies, Term? term = null, CancellationToken token = default);

    /// <summary>选课页面中显示的可选课程</summary>
    public Task<List<CourseSel>?> GetCourseSelection(CookieContainer cookies, CancellationToken token = default);

    /// <summary>选课页面中显示的已选课程</summary>
    public Task<List<CourseSel>?> GetSelectedCourse(CookieContainer cookies, CancellationToken token = default);

    /// <summary>课程任务</summary>
    /// <remarks><paramref name="code"/> 是课程任务代码</remarks>
    /// <param name="code">课程任务代码</param>
    public Task<List<Lesson>?> GetCourseTask(CookieContainer cookies, string code, CancellationToken token = default);

    /// <summary>考级成绩</summary>
    public Task<List<GradingExamScore>?> GetGradingExamScore(CookieContainer cookies, CancellationToken token = default);

    /// <summary>获取教学计划列表</summary>
    public Task<List<AvaliableTeachingPlan>?> GetTeachingPlanList(CookieContainer cookies, CancellationToken token = default);

    /// <summary>获取教学计划详情</summary>
    public Task<List<TeachingPlan>?> GetTeachingPlan(CookieContainer cookies, string teachingPlanCode, CancellationToken token = default);

    /// <summary>获取学期注册信息</summary>
    public Task<List<SemesterReg>?> GetSemesterRegistration(CookieContainer cookies, CancellationToken token = default);
}

public enum GetResetPWVertificationCodeResult
{
    Success,
    /// <remarks>需要过一段时间重试</remarks>
    AlreadySent,
    AccountOrPhoneNumberError,
    /// <remarks>由方法内部异常导致</remarks>
    UnknownError,
}
