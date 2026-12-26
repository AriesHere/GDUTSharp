using System.Net;
using GDUTSharp.Shared.Type;

namespace GDUTSharp.Interfaces;

/// <summary>教务处</summary>
/// <remarks>
/// 由于教务处功能与教学服务中心有重叠，此接口主要用于教务处特有的功能
/// <para>
/// 登录方式（自有登录）：<br/>
/// 通过 <see cref="GetCaptcha"/> 获取验证码，再通过 <see cref="Login"/> 登录
/// </para>
/// </remarks>
public interface ITeachingAffairsOfficeService
{
    /// <returns>JFIF 格式</returns>
    public Task<byte[]?> GetCaptcha(CookieContainer cookies, CancellationToken token = default);

    /// <summary>登录</summary>
    public Task<bool> Login(CookieContainer cookies, LoginInfo? loginInfo = null, LoginType loginType = LoginType.AuthServer, CancellationToken token = default);

    /// <summary>获取建筑信息</summary>
    /// <remarks>
    /// 建议缓存<br/>
    /// 注意：排序较为混乱，建议按 <see cref="Building.Campus"/> 拆分成多个列表，再分别按 <see cref="Building.BuildingName"/> 排字典序后使用<br/>
    /// <see cref="GDUTSharp.Shared.Helper.Process(List{Building})"/> 对此提供了一个实现
    /// </remarks>
    /// <returns>返回一个按 <see cref="Building.Campus"/> 分组连续的建筑列表</returns>
    public Task<List<Building>?> GetBuildings(CookieContainer cookies, CancellationToken token = default);

    /// <summary>获取教室信息</summary>
    /// <remarks>
    /// 建议缓存<br/>
    /// <paramref name="buildingId"/> 请通过 <see cref="GetBuildings"/> 获取
    /// </remarks>
    public Task<List<Classroom>?> GetClassrooms(CookieContainer cookies, string buildingId, CancellationToken token = default);

    /// <summary>获取某建筑对应日期下所有课室的课程</summary>
    /// <remarks>当 <paramref name="date"/> 为 null 时，获取当日课程</remarks>
    public Task<List<Lesson>?> GetLessons(CookieContainer cookies, string buildingId, DateOnly? date = null, CancellationToken token = default);
}
