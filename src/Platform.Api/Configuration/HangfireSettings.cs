namespace Platform.Api.Configuration;

public class HangfireSettings
{
    public required string Storage { get; set; }
    public int JobRetryAttempts { get; set; }
    public required string DashboardPath { get; set; }
    public required string DashboardTitle { get; set; }
    public required DashboardAuthorization DashboardAuthorization { get; set; }
}

public class DashboardAuthorization
{
    public bool Active { get; set; }
    public bool RequireSsl { get; set; }
    public bool SslRedirect { get; set; }
    public bool LoginCaseSensitive { get; set; }
    public List<BasicAuthUser>? Users { get; set; }
}

public class BasicAuthUser
{
    public required string Username { get; set; }
    public required string Password { get; set; }
}

public static class StorageName
{
    public const string Memory = "memory";
    public const string SqlServer = "sqlserver";
    public const string Postgres = "postgres";
}
