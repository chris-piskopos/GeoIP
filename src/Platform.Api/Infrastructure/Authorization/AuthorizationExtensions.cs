using Hangfire.Dashboard;
using Hangfire.Dashboard.BasicAuthorization;
using Platform.Api.Configuration;

namespace Platform.Api.Infrastructure.Authorization;

public static class AuthorizationExtensions
{
    public static IDashboardAuthorizationFilter? AddBasicAuthorization(this DashboardAuthorization dashboardAuthorization)
    {
        IDashboardAuthorizationFilter? basicAuthorization = null;
        if (dashboardAuthorization.Active && dashboardAuthorization.Users is not null)
        {
            List<BasicAuthAuthorizationUser> basicAuthAuthorizationUsers = [];
            foreach (var user in dashboardAuthorization.Users)
                basicAuthAuthorizationUsers.Add(new BasicAuthAuthorizationUser { Login = user.Username, PasswordClear = user.Password });

            basicAuthorization = new BasicAuthAuthorizationFilter(new BasicAuthAuthorizationFilterOptions
            {
                RequireSsl = dashboardAuthorization.RequireSsl,
                SslRedirect = dashboardAuthorization.SslRedirect,
                LoginCaseSensitive = dashboardAuthorization.LoginCaseSensitive,
                Users = basicAuthAuthorizationUsers
            });
        }
        return basicAuthorization;
    }
}
