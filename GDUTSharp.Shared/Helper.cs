using System.Diagnostics;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using GDUTSharp.Shared.Type;
using GDUTSharp.Shared.Json;

namespace GDUTSharp.Shared;

public static partial class Helper
{
    // string
    extension(string s)
    {
        public byte[] ToBytes() => Encoding.UTF8.GetBytes(s);

        /// <summary>将指定字符串重复若干次，且必定返回一个新的字符串</summary>
        public string Repeat(int count)
        {
            if (count <= 0) return string.Empty;
            else if (count == 1) return new(s);
            StringBuilder sb = new();
            for (int i = 0; i < count; i++) sb.Append(s);
            return sb.ToString();
        }

        /// <summary>
        /// 从字符串中提取 <paramref name="start"/> 和 <paramref name="end"/> 之间的内容，并返回 <paramref name="end"/> 的索引
        /// </summary>
        public string Extract(string start, string end, out int currentIndex, int startIndex = 0)
        {
            var index = s.IndexOf(start, startIndex) + start.Length;
            var endIndex = s.IndexOf(end, index);
            currentIndex = endIndex + end.Length;
            return s[index..endIndex];
        }

        /// <summary>同 <see cref="extension(string).Extract(string, string, out int, int)"/></summary>
        public string Extract(string start, char end, out int currentIndex, int startIndex = 0)
        {
            var index = s.IndexOf(start, startIndex) + start.Length;
            var endIndex = s.IndexOf(end, index);
            currentIndex = endIndex + 1;
            return s[index..endIndex];
        }

        /// <summary>
        /// 从字符串中提取 <paramref name="start"/> 和 <paramref name="end"/> 之间的内容，并返回 <paramref name="end"/> 的索引
        /// </summary>
        public string LastExtract(string start, string end, out int currentIndex, int? startIndex = null)
        {
            Debug.WriteLine(s);
            var endIndex = s.LastIndexOf(end, startIndex ?? s.Length);
            Debug.WriteLine(endIndex);
            var index = s.LastIndexOf(start, endIndex) + start.Length;
            currentIndex = index;
            return s[index..endIndex];
        }
    }

    // byte[]
    extension(byte[] bytes)
    {
        public string ToBase64() => Convert.ToBase64String(bytes);

        public byte[] Repeat(int count)
        {
            if (count <= 0) return Array.Empty<byte>();
            else if (count == 1) return [..bytes];
            byte[] result = new byte[bytes.Length * count];
            for (int i = 0; i < count; i++) Buffer.BlockCopy(bytes, 0, result, i * bytes.Length, bytes.Length);
            return result;
        }
    }

    // TextReader
    extension(TextReader reader)
    {
        /// <summary>读取非空行</summary>
        public string ReadValidLine()
        {
            string? content;
            do content = reader.ReadLine();
            while (string.IsNullOrWhiteSpace(content));
            return content;
        }
    }

    // List<Building>
    extension(List<Building> buildings)
    {
        /// <summary>将建筑列表按校区拆分并按建筑名称字典序排列</summary>
        public Dictionary<string, List<Building>> Process()
        {
            var result = new Dictionary<string, List<Building>>();
            foreach (var building in buildings)
            {
                if (!result.TryGetValue(building.Campus, out var list))
                {
                    list = [];
                    result.Add(building.Campus, list);
                }
                list.Add(building);
            }
            foreach (var item in result)
            {
                item.Value.Sort((x, y) => string.Compare(x.Name, y.Name, StringComparison.Ordinal));
            }
            return result;
        }
    }

    // CookieContainer
    extension(CookieContainer cookieContainer)
    {
        public void Save(string path)
        {
            var cookies = cookieContainer.GetAllCookies().Cast<Cookie>().ToList();
            var json = JsonSerializer.Serialize(cookies, AppJsonContext.Context.ListCookie);
            File.WriteAllText(path, json);
        }

        public static CookieContainer Load(string path)
        {
            var container = new CookieContainer();
            if (!File.Exists(path)) return container;
            var json = File.ReadAllText(path);
            var nullable = JsonSerializer.Deserialize(json, AppJsonContext.Context.ListCookie);
            if (nullable is { } cookies)
            {
                foreach (var cookie in cookies)
                    container.Add(cookie);
            }
            return container;
        }

    }

    public static Dictionary<TKey, TValue> AddIfNotExist<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue value) where TKey : notnull
    {
        if (!dictionary.TryGetValue(key, out _))
        {
            dictionary.Add(key, value);
        }
        return dictionary;
    }

    [GeneratedRegex(@"<option\s+value=""(?<value>[^""]*)""\s*>(?<text>.*?)</option>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    public static partial Regex NoticeCategoriesRegex();
}

public static class CryptoHelper
{
    public static byte[] AES_CBC_PKCS7_Encrypt(byte[] plaintext, byte[] key, byte[] iv)
    {
        using Aes aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        using ICryptoTransform encryptor = aes.CreateEncryptor();
        return encryptor.TransformFinalBlock(plaintext, 0, plaintext.Length);
    }

    public static byte[] AES_CBC_PKCS7_Decrypt(byte[] cipherText, byte[] key, byte[] iv)
    {
        using Aes aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        using ICryptoTransform decryptor = aes.CreateDecryptor();
        return decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
    }

    public static byte[] AES_ECB_PKCS7_Encrypt(byte[] plaintext, byte[] key)
    {
        using Aes aes = Aes.Create();
        aes.Key = key;
        aes.Mode = CipherMode.ECB;
        aes.Padding = PaddingMode.PKCS7;
        using ICryptoTransform encryptor = aes.CreateEncryptor();
        return encryptor.TransformFinalBlock(plaintext, 0, plaintext.Length);
    }

    public static byte[] AES_ECB_PKCS7_Decrypt(byte[] cipherText, byte[] key)
    {
        using Aes aes = Aes.Create();
        aes.Key = key;
        aes.Mode = CipherMode.ECB;
        aes.Padding = PaddingMode.PKCS7;
        using ICryptoTransform decryptor = aes.CreateDecryptor();
        return decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
    }
}
