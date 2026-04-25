using Hangfire.Dashboard;
using System.Text;
namespace Web.Api.Filters;

/// <summary>
/// Basic auth protection for Hangfire dashboard using credentials from configuration.
/// </summary>
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    private readonly HangfireSettings _settings;
    // Constructor to inject HangfireSettings from configuration
    /// <summary>
    /// Initializes a new instance of the <see cref="HangfireAuthorizationFilter"/> class with the specified options.
    /// </summary>
    /// <param name="options">The options containing Hangfire settings.</param>
    public HangfireAuthorizationFilter(IOptions<AppSettings> options)
    {
        _settings = options.Value.Hangfire;
    }
    /// <summary>
    /// Authorizes access to the Hangfire dashboard based on the configured username and password.
    /// </summary>
    
    public bool Authorize(DashboardContext context)
    {
        HttpContext httpContext = context.GetHttpContext();
        IWebHostEnvironment env = httpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();

        if (_settings.Dashboard.AllowAnonymousInDevelopment && env.IsDevelopment())
        {
            return true;
        }

        if (string.IsNullOrEmpty(_settings.Dashboard.Username) || string.IsNullOrEmpty(_settings.Dashboard.Password))
        {
            // Fail closed if credentials are not configured
            httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            httpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Hangfire\"";
            return false;
        }

        string header = httpContext.Request.Headers["Authorization"].FirstOrDefault();
        if (!string.IsNullOrEmpty(header) && header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        {
            string encodedCredentials = header["Basic ".Length..].Trim();
            string decodedCredentials;
            try
            {
                decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
            }
            catch (FormatException)
            {
                httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                httpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Hangfire\"";
                return false;
            }

            int sepIndex = decodedCredentials.IndexOf(':');
            if (sepIndex > 0)
            {
                string userPart = decodedCredentials.Substring(0, sepIndex);
                string passPart = decodedCredentials.Substring(sepIndex + 1);
                if (userPart == _settings.Dashboard.Username && passPart == _settings.Dashboard.Password)
                {
                    return true;
                }
            }
        }

        httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
        httpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Hangfire\"";
        return false;
    }
}
