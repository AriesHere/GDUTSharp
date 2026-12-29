using GDUTSharp.Shared;
using GDUTSharp.Shared.Type;

namespace GDUTSharp.Interfaces;

/// <summary>通知简讯网</summary>
/// <remarks>
/// 首次使用时需要先调用 <see cref="Preprocess"/> 获取各分类的 id（同时也会设置 Cookies，若无此步，
/// 则无法获取通知数据），之后再调用 <see cref="GetNoticeCollection"/> 获取对应分类的通知列表
/// <para>
/// 注意：主分类并不对应通知公文网上的栏目。此外由于无法找到足够优雅的实现，也不会添加对此的支持<br/>
/// </para>
/// </remarks>
public interface INoticeService
{
    public const int DefaultPageSize = 20;

    /// <summary>预处理</summary>
    /// <remarks>
    /// 由于通知公文网的特殊性，无法单独获取各分类信息，必须先进行预处理，获得各分类的 id<br/>
    /// </remarks>
    /// <returns>
    /// 主分类中会包含以下分类的 id：
    /// <list type="bullet">
    ///   <item>校内通知</item>
    ///   <item>公示公告</item>
    ///   <item>部处简讯</item>
    ///   <item>学院简讯</item>
    ///   <item>招标公告</item>
    ///   <item>招标结果</item>
    ///   <item>学校公文</item>
    ///   <item>旧公文网</item>
    /// </list>
    /// </returns>
    public Task<(Dictionary<string, string> MainCategories, Dictionary<string, string> SubCategories)?> Preprocess(CancellationToken token = default);

    /// <summary>
    /// 通过分类的 id 来获取对应分类的 NoticeCollection
    /// </summary>
    /// <remarks><b>注意：</b>本方法中返回值的 <see cref="NoticeCollection.Total"/> 必定为 0</remarks>
    public Task<NoticeCollection?> GetNoticeCollection(
        string id,
        int pageNumber,
        int pageSize = DefaultPageSize,
        CancellationToken token = default);

    /// <remarks>
    /// <b>注意：</b>本方法中返回值的 <see cref="NoticeCollection.Total"/> 为总查询到的条数
    /// </remarks>
    /// <param name="departmentId">通过 <see cref="Preprocess"/> 获取（副分类）</param>
    /// <param name="newsTypeId">通过 <see cref="Preprocess"/> 获取（主分类）</param>
    public Task<NoticeCollection?> QueryNotices(
        int pageNumber,
        int pageSize = DefaultPageSize,
        string? subject = null,
        string? departmentId = null,
        string? newsTypeId = null,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        CancellationToken token = default);

    /// <summary>拼接通知详情的 url</summary>
    /// TODO: 此方法已由 <see cref="Notice"/> 内部实现，不再需要在此定义
    public static string GetNoticeDetailUrl(string id) => GSConst.NoticeDetail + id;

    /// <summary>拼接通知图片的 url</summary>
    /// <remarks><paramref name="imageUrl"/> 是 <see cref="Notice.ImageUrl"/></remarks>
    /// <param name="imageUrl">使用 <see cref="Notice.ImageUrl"/></param>
    /// TODO: 此方法已由 <see cref="Notice"/> 内部实现，不再需要在此定义
    public static string GetNoticeImageUrl(string imageUrl) => GSConst.NoticeBase + imageUrl;
}
