using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using GDUTSharp.Interfaces;
using GDUTSharp.Shared;
using GDUTSharp.Shared.Attributes;
using GDUTSharp.Shared.Exceptions;
using GDUTSharp.Shared.Type;
using Microsoft.Extensions.Logging;

namespace GDUTSharp.Services;

[RegisterToDI(nameof(ITeachingAffairsOfficeService))]
public class TeachingAffairsOfficeService(
    ILogger<TeachingAffairsOfficeService> logger,
    ICommonClient client,
    IAuthService auth)
    : ITeachingAffairsOfficeService
{
    protected readonly ILogger<TeachingAffairsOfficeService> _logger = logger;
    protected readonly IAuthService _authService = auth;
    protected readonly ICommonClient _client = client;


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

    public virtual async Task<bool> Login(
        CookieContainer cookies,
        LoginInfo? loginInfo = null,
        LoginType loginType = LoginType.AuthServer,
        CancellationToken token = default)
    {
        HttpRequestMessage? request = null;
        HttpResponseMessage? response = null;
        try
        {
            switch (loginType)
            {
                case LoginType.AuthServer:
                    {
                        throw new NotImplementedException();
                        // 以下复制自 AcademicAffairsService.Login，需要修改
                        //response = await _authService.LoginAndAuth(cookies, AuthServices.AcademicAffairs, loginInfo, token);
                        //if (response is null) return false;
                        //using var reader = new StreamReader(response.Content.ReadAsStream(token));
                        //reader.ReadLine();  // skip
                        //return reader.ReadLine()?.StartsWith("<!-- 移动端 -->") == false;
                    }
                case LoginType.Self:
                    {
                        request = new(HttpMethod.Get, GSConst.TeachingAffairOfficeWelcome);
                        response = await _client.SendAsync(cookies, request, false, token);
                        request.Dispose();
                        using var stream = response.Content.ReadAsStream(token);
                        using var reader = new StreamReader(stream);
                        if (reader.ReadLine()?.StartsWith("<!DOCTYPE html>") == true)   // 需要登录
                        {
                            response.Dispose();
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
                            try
                            {
                                request = ICommonClient.CreateRequest(
                                    HttpMethod.Post, GSConst.TeachingAffairOfficeSelfLogin, content, GSConst.TeachingAffairOfficeSelfLogin);
                                response = await _client.SendAsync(cookies, request, false, token);
                                request.Dispose();
                            }
                            catch (CrossSiteException)
                            {
                                return true;
                            }
                            return false;
                        }
                        else return true;
                    }
                default:
                    throw new InvalidDataException();
            }
        }
        catch (Exception e)
        {
            Log.TryFailed(_logger, "登录", e);
            return false;
        }
        finally
        {
            request?.Dispose();
            response?.Dispose();
        }
    }
}
