using System;
using System.Collections.Generic;
using System.Text;

namespace SharedKernel.Helper;

public class AppSettings
{
    public bool AddBufferSize { get; set; }
    public bool EncryptResponseData { get; set; }
    public int EncryptResponseDataBufferSize { get; set; }
    public bool IsLive { get; set; }
    public bool UseEncryptedPayload { get; set; }
    public bool SwaggerEnabled { get; set; }
    public IReadOnlyList<string> WhitelistedEndpoints { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> WhitelistForUnencryptedResponse { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> AllowedOrigins { get; set; } = Array.Empty<string>();
    public CorsSettings Cors { get; set; } = new CorsSettings();
    public ApiKeySettings ApiKey { get; set; } = new();
    public PaymentSecuritySettings PaymentSecurity { get; set; } = new();
    public JwtSettings Jwt { get; set; } = new JwtSettings();
    public SecurityHeadersSettings SecurityHeaders { get; set; } = new();
    public HangfireSettings Hangfire { get; set; } = new();
}

public class PaymentSecuritySettings
{
    public string EncryptionKey { get; set; } = string.Empty;
    public string EncryptionIv { get; set; } = string.Empty;
}
    

public class ApiKeySettings
{
    public bool Enabled { get; set; }
    public string HeaderName { get; set; } = "X-Api-Key";
}
public class SecurityHeadersSettings
{
    public bool Enabled { get; set; } = true;
    public string XssProtection { get; set; } = "1; mode=block";
    public string StrictTransportSecurity { get; set; } = "max-age=31536000; includeSubDomains; preload";
    public string XFrameOptions { get; set; } = "SAMEORIGIN";
    public string XContentTypeOptions { get; set; } = "nosniff";
    public string ContentSecurityPolicy { get; set; } = "frame-ancestors 'none';";
    public string ReferrerPolicy { get; set; } = "no-referrer";
    public string FeaturePolicy { get; set; } = "geolocation 'self'; microphone 'none'";
    public string PermissionPolicy { get; set; } = "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()";
    public bool RemoveServerHeader { get; set; } = true;
}
public class HangfireSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public int WorkerCount { get; set; }
    public string JobExpirationDays { get; set; } = default!;
    public bool Enabled { get; set; }
    public bool UseRedis { get; set; }
    public HangfireDashboardSettings Dashboard { get; set; } = new();
}
public class HangfireDashboardSettings
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool AllowAnonymousInDevelopment { get; set; }
}

public class JwtSettings
{
    public string SecretKey { get; set; } = string.Empty;
    // For legacy config compatibility
    public string Secret
    {
        get => SecretKey;
        set => SecretKey = value;
    }
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; }
    public string AccessTokenCookieName { get; set; } = "Authorization";
    public string RefreshTokenCookieName { get; set; } = "RefreshToken";
    public int RefreshTokenExpiryDays { get; set; } = 14;
}
public class CorsSettings
{
    public IList<string> AllowedOrigins { get; } = new List<string>();
    public IList<string> AllowedMethods { get; } = new List<string>();
    public IList<string> AllowedHeaders { get; } = new List<string>();
}