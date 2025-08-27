using System.Text.Json;

namespace Platform.Shared.Extensions;

public static class DeserializeExtensions
{
    private static readonly JsonSerializerOptions defaultSerializerSettings =
        new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

    public static T? Deserialize<T>(this string json)
    {
        return JsonSerializer.Deserialize<T>(json, defaultSerializerSettings);
    }
}
