using System.Net;
using GDUTSharp.Shared.Type;

namespace GDUTSharp.Interfaces;

/// <summary>体质测试系统</summary>
/// <remarks>
/// 登录方式：先调用 <see cref="GetCaptcha"/> 获取验证码，将学号、密码和验证码
/// 填入 <see cref="LoginInfo.Captcha"/> 后调用 <see cref="Login"/>
/// </remarks>
public interface ISportsTestService
{
    /// <returns>GIF89a 格式</returns>
    public Task<byte[]?> GetCaptcha(CookieContainer cookies, CancellationToken token = default);

    /// <remarks>
    /// 不使用统一认证中心认证服务，使用自己的账号密码<br/>
    /// 请先调用 <see cref="GetCaptcha"/>，将验证码填入 <paramref name="loginInfo"/>
    /// 的 Chaptcha 属性中，再调用本方法。
    /// </remarks>
    public Task<bool> Login(CookieContainer cookies, LoginInfo loginInfo, CancellationToken token = default);

    /// <summary>获取特定年份的体测成绩</summary>
    /// <remarks>
    /// 成绩录入需要时间，因此最新一年可能需要过一段时间才能获得当年成绩数据。
    /// <para>
    /// 当<b>**且仅当**</b> <paramref name="year"/> 为 null 时获取的是当年的成绩。<br/>
    /// 仅 <paramref name="year"/> 为 null 时，返回结果中的 AvaliableYear 才有其它年份，
    /// 否则只有当年年份，AvaliableYear[0] 必定是当年年份<br/>
    /// AvaliableYear 中的数据是从晚到早的，即 ["2026", "2025", "2024"]
    /// </para>
    /// </remarks>
    /// <param name="year">四位数年份，如“2026”</param>
    public Task<(SportsTestScore Score, List<string> AvaliableYear)?> GetScore(CookieContainer cookies, string? year = null, CancellationToken token = default);
}
