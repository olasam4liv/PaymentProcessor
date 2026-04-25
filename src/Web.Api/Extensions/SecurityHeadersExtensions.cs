namespace Web.Api.Extensions;

public static class SecurityHeadersExtensions
{
/// <summary>
/// Security headers  middleware 
/// </summary>
/// <param name="app"></param>
/// <returns></returns>
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
    {
        IOptions<AppSettings> appSettings = app.ApplicationServices.GetRequiredService<IOptions<AppSettings>>();
        SecurityHeadersSettings securityHeaders = appSettings.Value.SecurityHeaders;

        if (!securityHeaders.Enabled)
        {
            return app;
        }

        app.Use(async (context, next) =>
        {
            // Set X-XSS-Protection Header
            if (!string.IsNullOrEmpty(securityHeaders.XssProtection))
            {
                context.Response.Headers.Append("X-XSS-Protection", securityHeaders.XssProtection);
            }
            
            // Set Strict-Transport-Security Header
            if (!string.IsNullOrEmpty(securityHeaders.StrictTransportSecurity))
            {
                context.Response.Headers.Append("Strict-Transport-Security", securityHeaders.StrictTransportSecurity);
            }
            
            // Set X-Frame-Options Header
            if (!string.IsNullOrEmpty(securityHeaders.XFrameOptions))
            {
                context.Response.Headers.Append("X-Frame-Options", securityHeaders.XFrameOptions);
            }
            
            // Set X-Content-Type-Options Header
            if (!string.IsNullOrEmpty(securityHeaders.XContentTypeOptions))
            {
                context.Response.Headers.Append("X-Content-Type-Options", securityHeaders.XContentTypeOptions);
            }
            
            // Set Content-Security-Policy Header
            if (!string.IsNullOrEmpty(securityHeaders.ContentSecurityPolicy))
            {
                context.Response.Headers.Append("Content-Security-Policy", securityHeaders.ContentSecurityPolicy);
            }
            
            // Set Referrer-Policy Header
            if (!string.IsNullOrEmpty(securityHeaders.ReferrerPolicy))
            {
                context.Response.Headers.Append("Referrer-Policy", securityHeaders.ReferrerPolicy);
            }
            
            // Set Feature-Policy Header
            if (!string.IsNullOrEmpty(securityHeaders.FeaturePolicy))
            {
                context.Response.Headers.Append("Feature-Policy", securityHeaders.FeaturePolicy);
            }
            
            // Set Permission-Policy Header
            if (!string.IsNullOrEmpty(securityHeaders.PermissionPolicy))
            {
                context.Response.Headers.Append("Permission-Policy", securityHeaders.PermissionPolicy);
            }
            
            // Remove server identification headers
            if (securityHeaders.RemoveServerHeader)
            {
                context.Response.Headers.Remove("Server");
                context.Response.Headers.Remove("server");
                context.Response.Headers.Remove("x-powered-by");
            }

            await next();
        });
        
        return app;
    }
}
