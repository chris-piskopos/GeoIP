using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace Platform.Shared.Extensions;

public static class HttpExtensions
{
    public static string GetRequestIP(this IHttpContextAccessor httpContextAccessor, bool tryUseXForwardHeader = true)
    {
        string? ip = null;

        // X-Forwarded-For (csv list):  Using the First entry in the list seems to work
        // for 99% of cases however it has been suggested that a better (although tedious)
        // approach might be to read each IP from right to left and use the first public IP.
        // http://stackoverflow.com/a/43554000/538763
        //
        if (tryUseXForwardHeader)
            ip = httpContextAccessor?.GetHeaderValueAs<string>("X-Forwarded-For")?.SplitCsv()?.FirstOrDefault();

        if (ip!.IsNullOrWhitespace() && httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress != null)
            ip = httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();

        if (ip!.IsNullOrWhitespace())
            ip = httpContextAccessor?.GetHeaderValueAs<string>("REMOTE_ADDR");

        if (ip!.IsNullOrWhitespace())
            throw new Exception("Unable to determine caller's IP.");

        return ip!;
    }

    public static string GetRequestIP(this HttpContext httpContext, bool tryUseXForwardHeader = true)
    {
        string? ip = null;

        // X-Forwarded-For (csv list):  Using the First entry in the list seems to work
        // for 99% of cases however it has been suggested that a better (although tedious)
        // approach might be to read each IP from right to left and use the first public IP.
        // http://stackoverflow.com/a/43554000/538763
        //
        if (tryUseXForwardHeader)
            ip = httpContext?.GetHeaderValueAs<string>("X-Forwarded-For")?.SplitCsv()?.FirstOrDefault();

        if (ip!.IsNullOrWhitespace() && httpContext?.Connection?.RemoteIpAddress != null)
            ip = httpContext.Connection.RemoteIpAddress.ToString();

        if (ip!.IsNullOrWhitespace())
            ip = httpContext?.GetHeaderValueAs<string>("REMOTE_ADDR");

        if (ip!.IsNullOrWhitespace())
            throw new Exception("Unable to determine caller's IP.");

        return ip!;
    }

    public static T? GetHeaderValueAs<T>(this IHttpContextAccessor httpContextAccessor, string headerName)
    {
        if (httpContextAccessor.HttpContext?.Request?.Headers?.TryGetValue(headerName, out StringValues values) ?? false)
        {
            string rawValues = values.ToString();   // writes out as Csv when there are multiple.

            if (!rawValues.IsNullOrWhitespace())
                return (T)Convert.ChangeType(values.ToString(), typeof(T));
        }
        return default;
    }

    public static T? GetHeaderValueAs<T>(this HttpContext httpContext, string headerName)
    {
        if (httpContext?.Request?.Headers?.TryGetValue(headerName, out StringValues values) ?? false)
        {
            string rawValues = values.ToString();   // writes out as Csv when there are multiple.

            if (!rawValues.IsNullOrWhitespace())
                return (T)Convert.ChangeType(values.ToString(), typeof(T));
        }
        return default;
    }

    public static List<string>? SplitCsv(this string csvList, bool nullOrWhitespaceInputReturnsNull = false)
    {
        if (string.IsNullOrWhiteSpace(csvList))
            return nullOrWhitespaceInputReturnsNull ? null : [];

        return csvList
            .TrimEnd(',')
            .Split(',')
            .AsEnumerable()
            .Select(s => s.Trim())
            .ToList();
    }

    public static bool IsNullOrWhitespace(this string s)
    {
        return string.IsNullOrWhiteSpace(s);
    }

    public static BasicAuthenticationCredentials GetBasicAuthenticationCredentials(this HttpContext httpContext)
    {
        BasicAuthenticationCredentials? credentials = null;

        string authHeader = httpContext?.Request?.Headers?.Authorization!;

        if (authHeader != null && authHeader.StartsWith("Basic"))
        {
            string encodedUsernamePassword = authHeader["Basic ".Length..].Trim();
            Encoding encoding = Encoding.GetEncoding("iso-8859-1");
            string usernamePassword = encoding.GetString(Convert.FromBase64String(encodedUsernamePassword));

            int seperatorIndex = usernamePassword.IndexOf(':');

            var username = usernamePassword[..seperatorIndex];
            var password = usernamePassword[(seperatorIndex + 1)..];

            credentials = new BasicAuthenticationCredentials { Username = username, Password = password };
        }

        return credentials!;
    }

    public static string? BaseUrl(this HttpRequest req)
    {
        if (req == null) return null;
        var uriBuilder = new UriBuilder(req.Scheme, req.Host.Host, req.Host.Port ?? -1);
        if (uriBuilder.Uri.IsDefaultPort)
            uriBuilder.Port = -1;
        return uriBuilder.Uri.AbsoluteUri;
    }
}

public class BasicAuthenticationCredentials
{
    public string? Username { get; set; }
    public string? Password { get; set; }
}
