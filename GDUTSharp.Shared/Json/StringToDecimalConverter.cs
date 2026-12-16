using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GDUTSharp.Shared.Json;

/// <summary>将 <see cref="string"/> 转换为 <see cref="decimal"/></summary>
/// <remarks>如果字符串为空或仅包含空白字符，则返回 0</remarks>
public class StringToDecimalConverter : JsonConverter<decimal>
{
    public override decimal Read(ref Utf8JsonReader reader, System.Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Number:
                return reader.GetDecimal();
            case JsonTokenType.String:
                var s = reader.GetString();
                if (string.IsNullOrWhiteSpace(s)) return 0;
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var d))
                    return d;
                throw new JsonException($"无法将字符串 \"{s}\" 转换为 decimal");
            case JsonTokenType.Null:
                return 0;
            default:
                throw new JsonException($"不支持的 TokenType: {reader.TokenType}");
        }
    }

    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
    {
        throw new NotSupportedException();
    }
}
