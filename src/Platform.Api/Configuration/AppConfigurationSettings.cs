namespace Platform.Api.Configuration;

public class AppConfigurationSettings
{
    public required string Name { get; set; }
    public bool InitializeData { get; set; }
    public bool SeedData { get; set; }
}
