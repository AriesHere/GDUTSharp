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
    public Task<bool> Login(CookieContainer cookies, LoginInfo? loginInfo = null, LoginType loginType = LoginType.AuthServer, CancellationToken token = default);

    /// <summary>获取建筑信息</summary>
    /// <remarks>
    /// 注意：排序较为混乱，建议按 <see cref="Building.Campus"/> 拆分成多个列表，再分别按 <see cref="Building.BuildingName"/> 排字典序后使用<br/>
    /// <see cref="GDUTSharp.Shared.Helper.Process(List{Building})"/> 对此提供了一个实现
    /// </remarks>
    /// <returns>返回一个按 <see cref="Building.Campus"/> 分组连续的建筑列表</returns>
    public Task<List<Building>?> GetBuildings(CookieContainer cookies, CancellationToken token = default);

    /// <summary>获取教室信息</summary>
    /// <remarks><paramref name="buildingId"/> 请通过 <see cref="GetBuildings"/> 获取</remarks>
    public Task<List<Classroom>?> GetClassrooms(CookieContainer cookies, string buildingId, CancellationToken token = default);

    /// <summary>获取某建筑对应日期下所有课室的课程</summary>
    /// <remarks>当 <paramref name="date"/> 为 null 时，获取当日课程</remarks>
    public Task<List<Lesson>?> GetLessons(CookieContainer cookies, string buildingId, DateOnly? date = null, CancellationToken token = default);
}
