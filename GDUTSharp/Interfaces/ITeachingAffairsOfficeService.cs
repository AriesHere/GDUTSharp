using System.Net;
using GDUTSharp.Shared.Type;

namespace GDUTSharp.Interfaces;

/// <summary>教务处</summary>
/// <remarks>由于教务处功能与教学服务中心有重叠，此接口主要用于教务处特有的功能</remarks>
public interface ITeachingAffairsOfficeService
{
    /// <returns>JFIF 格式</returns>
    public Task<byte[]?> GetCaptcha(CookieContainer cookies, CancellationToken token = default);

    /// <summary>检查登录状态</summary>
    /// <returns>若登录状态有效，则返回 true</returns>
    public Task<bool> LoginStatus(CookieContainer cookies, CancellationToken token = default);

    /// <summary>登录</summary>
    /// <remarks>这里使用的是自有登录，因为暂时无法处理统一认证中心认证教务处时“系统异常”的问题</remarks>
    public Task<bool> Login(CookieContainer cookies, LoginInfo? loginInfo = null, CancellationToken token = default);
}
