using System.Net;
using GDUTSharp.Shared.Type;

namespace GDUTSharp.Interfaces;

/// <summary>教务处</summary>
/// <remarks>由于教务处功能与教学服务中心有重叠，此接口主要用于教务处特有的功能</remarks>
public interface ITeachingAffairsOfficeService
{
    /// <returns>JFIF 格式</returns>
    public Task<byte[]?> GetCaptcha(CookieContainer cookies, CancellationToken token = default);

    /// <summary>登录</summary>
    public Task<bool> Login(
        CookieContainer cookies,
        LoginInfo? loginInfo = null,
        LoginType loginType = LoginType.AuthServer,
        CancellationToken token = default);
}
