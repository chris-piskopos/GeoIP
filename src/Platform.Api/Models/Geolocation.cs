using System.Text.Json.Serialization;

namespace Platform.Api.Models;

public record Geolocation
{
    [JsonPropertyName("query")] public string? IP { get; set; }
    [JsonPropertyName("countryCode")] public string? CountryCode { get; set; }
    [JsonPropertyName("country")] public string? CountryName { get; set; }
    [JsonPropertyName("lat")] public double? Latitude { get; set; }
    [JsonPropertyName("lon")] public double? Longitude { get; set; }
}
