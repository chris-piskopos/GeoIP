using System;

namespace Platform.Shared.Configuration;

/// <summary>
/// It uses the JSON configuration provider and binds to the section CORS of the appsettings.json file.
/// </summary>
public class CORS
{
    public bool AllowAnyOrigin { get; set; }
    public List<string>? AllowedOrigins { get; set; }
}
