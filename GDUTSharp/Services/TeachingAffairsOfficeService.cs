using System.Net;
using System.Net.Http.Json;
using GDUTSharp.Interfaces;
using GDUTSharp.Shared;
using GDUTSharp.Shared.Attributes;
using GDUTSharp.Shared.Exceptions;
using GDUTSharp.Shared.Json;
using GDUTSharp.Shared.Type;
using Microsoft.Extensions.Logging;

namespace GDUTSharp.Services;

[RegisterToDI(nameof(ITeachingAffairsOfficeService))]
public class TeachingAffairsOfficeService(ILogger<TeachingAffairsOfficeService> logger, IAuthService auth, ICommonClient client) : ITeachingAffairsOfficeService
{
    protected readonly ILogger<TeachingAffairsOfficeService> _logger = logger;
    protected readonly IAuthService _auth = auth;
    protected readonly ICommonClient _client = client;

    public virtual async Task<bool> LoginStatus(CookieContainer cookies, CancellationToken token = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, GSConst.TeachingAffairOfficeWelcome);
            using var response = await _client.SendAsync(cookies, request, false, token);
            return true;
        }
        catch (CrossSiteException)   // 需要登录（这里应该是跳转到了微信认证，但我们不走这条路）
        {
            return false;
        }
    }

    public virtual async Task<byte[]?> GetCaptcha(CookieContainer cookies, CancellationToken token = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, GSConst.TeachingAffairOfficeGetCaptcha + DateTimeOffset.Now.ToUnixTimeMilliseconds());
            using var response = await _client.SendAsync(null, request, false, token);
            return await response.Content.ReadAsByteArrayAsync(token);
        }
        catch (Exception e)
        {
            Log.TryFailed(_logger, "请求验证码", e);
            return null;
        }
    }

    public virtual async Task<bool> Login(CookieContainer cookies, LoginInfo? loginInfo = null, LoginType loginType = LoginType.AuthServer, CancellationToken token = default)
    {
        try
        {
            switch (loginType)
            {
                case LoginType.Self:
                    {
                        Log.Login(_logger);
                        if (loginInfo is null)
                        {
                            Log.LoginFailed(_logger, null);
                            return false;
                        }
                        if (loginInfo.Captcha.Length != 4)
                        {
                            Log.CaptchaFailed(_logger, null);
                            return false;
                        }
                        var plaintext = loginInfo.Captcha.Repeat(4).ToBytes();
                        var content = new Dictionary<string, string>
                        {
                            { "account", loginInfo.UserName },
                            { "password", Convert.ToHexString(CryptoHelper.AES_ECB_PKCS7_Encrypt(loginInfo.Password.ToBytes(), plaintext)) },
                            { "vcode", loginInfo.Captcha },
                        };
                        using var request = ICommonClient.CreateRequest(
                            HttpMethod.Post, GSConst.TeachingAffairOfficeSelfLogin, content, GSConst.TeachingAffairOfficeSelfLogin);
                        using var response = await _client.SendAsync(cookies, request, false, token);
                        return !(await response.Content.ReadAsStringAsync(token)).StartsWith("{\"code\":-");
                    }
                case LoginType.AuthServer:
                default:
                    {
                        using var response = await _auth.LoginAndAuth(cookies, AuthServices.TeachingAffairsOffice, loginInfo, token);
                        if (response is null) return false;
                        return response.StatusCode == HttpStatusCode.InternalServerError;
                    }
            }
        }
        catch (Exception e)
        {
            Log.TryFailed(_logger, "登录", e);
            return false;
        }
    }

    public virtual async Task<List<Building>?> GetBuildings(CookieContainer cookies, CancellationToken token = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, GSConst.TeachingAffairOfficeGetBuildings);
            using var response = await _client.SendAsync(cookies, request, false, token);
            return await response.Content.ReadFromJsonAsync(AppJsonContext.Default.BuildingDtoCollection, token);
        }
        catch (Exception e)
        {
            Log.TryFailed(_logger, "获取建筑信息", e);
            return null;
        }
    }


    public virtual async Task<List<Classroom>?> GetClassrooms(CookieContainer cookies, string buildingId, CancellationToken token = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, GSConst.TeachingAffairOfficeGetAllClassrooms + buildingId);
            using var response = await _client.SendAsync(cookies, request, false, token);
            var content = await response.Content.ReadAsStringAsync(token);
            List<Classroom> result = [];
            content.Extract("<th class=\"js\">", "</th>", out var cur); // skip
            // TODO: 由于早期开发时 Extract() 的设计缺陷，这里只能通过这种方法来结束循环，需要替换为更优雅的实现
            // 认为课室数量不会超过 128，课室名称长度不会超过 32
            for (int i = 0; i < 128; i++)
            {
                var classroom = new Classroom
                {
                    Name = content.Extract("<th class=\"js\">", "</th>", out cur, cur),
                    Capacity = int.Parse(content.Extract("<td data-rnrs=\"", "\"", out cur, cur)),
                };
                if (classroom.Name.Length > 32) break;
                else result.Add(classroom);
            }
            return result;
        }
        catch (Exception e)
        {
            Log.TryFailed(_logger, "获取教室信息", e);
            return null;
        }
    }

    public virtual async Task<List<Lesson>?> GetLessons(
        CookieContainer cookies,
        string buildingId,
        DateOnly? date = null,
        CancellationToken token = default)
    {
        try
        {
            var url = date is null ? GSConst.TeachingAffairOfficeGetTodayOccupiedClassrooms + buildingId:
                string.Format(GSConst.TeachingAffairOfficeGetOccupiedClassrooms, buildingId, ((DateOnly)date).ToString("yyyy-MM-dd"));
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            using var response = await _client.SendAsync(cookies, request, false, token);
            return await response.Content.ReadFromJsonAsync(AppJsonContext.Default.LessonTeachingAffairsOfficeDtoCollection, token);
        }
        catch (Exception e)
        {
            Log.TryFailed(_logger, "获取课程信息", e);
            return null;
        }
    }
}
