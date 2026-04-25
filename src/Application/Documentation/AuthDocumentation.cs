using System.Text;
using System.Text.Json;

namespace Application.Documentation;
/// <summary>
/// Generates documentation for authentication endpoints and integration guides
/// </summary>
public class AuthDocumentation
{

    /// <summary>
    /// Generates an HTML documentation page for authentication endpoints, including request/response examples and security notes.
    /// </summary>
    /// <returns>The HTML documentation as a string.</returns>
    public string GenerateHtml()
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang='en'>");
        sb.AppendLine("<head>");
        sb.AppendLine("    <meta charset='UTF-8'>");
        sb.AppendLine("    <meta name='viewport' content='width=device-width, initial-scale=1.0'>");
        sb.AppendLine("    <title>Authentication Integration Guide</title>");
        sb.AppendLine("    <style>");
        sb.AppendLine("        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 40px; background: #f5f5f5; }");
        sb.AppendLine("        .container { max-width: 1200px; margin: 0 auto; background: white; padding: 40px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }");
        sb.AppendLine("        h1 { color: #2c3e50; border-bottom: 3px solid #000000; padding-bottom: 10px; }");
        sb.AppendLine("        h2 { color: #34495e; margin-top: 30px; border-left: 4px solid #000000; padding-left: 15px; }");
        sb.AppendLine("        h3 { color: #34495e; margin-top: 20px; }");
        sb.AppendLine("        .endpoint { background: #ecf0f1; padding: 15px; border-left: 4px solid #3498db; margin: 20px 0; border-radius: 4px; }");
        sb.AppendLine("        .method { display: inline-block; padding: 4px 12px; border-radius: 4px; font-weight: bold; color: white; margin-right: 10px; }");
        sb.AppendLine("        .post { background: #3498db; }");
        sb.AppendLine("        .get { background: #27ae60; }");
        sb.AppendLine("        .put { background: #f39c12; }");
        sb.AppendLine("        .path { font-family: 'Courier New', monospace; background: #2c3e50; color: #ecf0f1; padding: 8px 12px; border-radius: 4px; display: inline-block; margin: 10px 0; }");
        sb.AppendLine("        .payload { background: #f8f9fa; border: 1px solid #ddd; padding: 15px; margin: 10px 0; border-radius: 4px; }");
        sb.AppendLine("        .response { background: #f0f8f0; border: 1px solid #27ae60; padding: 15px; margin: 10px 0; border-radius: 4px; }");
        sb.AppendLine("        .error-response { background: #fef5f5; border: 1px solid #e74c3c; padding: 15px; margin: 10px 0; border-radius: 4px; }");
        sb.AppendLine("        .code-block { background: #2c3e50; color: #ecf0f1; padding: 15px; border-radius: 4px; overflow-x: auto; font-family: 'Courier New', monospace; margin: 10px 0; }");
        sb.AppendLine("        .header { color: #7f8c8d; font-size: 0.9em; margin-top: 10px; }");
        sb.AppendLine("        .note { background: #fff3cd; border-left: 4px solid #ffc107; padding: 15px; margin: 15px 0; border-radius: 4px; }");
        sb.AppendLine("        .success { color: #27ae60; font-weight: bold; }");
        sb.AppendLine("        .error { color: #e74c3c; font-weight: bold; }");
        sb.AppendLine("        table { width: 100%; border-collapse: collapse; margin: 15px 0; }");
        sb.AppendLine("        th { background: #000000; color: white; padding: 12px; text-align: left; }");
        sb.AppendLine("        td { padding: 12px; border-bottom: 1px solid #ecf0f1; }");
        sb.AppendLine("        tr:hover { background: #f8f9fa; }");
        sb.AppendLine("        .footer { margin-top: 40px; padding-top: 20px; border-top: 1px solid #ecf0f1; color: #7f8c8d; text-align: center; }");
        sb.AppendLine("    </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("    <div class='container'>");
        sb.AppendLine("        <h1>🔐 API Docs - Authentication Integration Guide</h1>");
        sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"        <p><strong>Last Updated:</strong> {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC | <strong>API Version:</strong> 1.0</p>");

        sb.AppendLine("        <div class='note'>");
        sb.AppendLine("            <strong>📌 Important:</strong> All authentication endpoints require Content-Type: application/json header.");
        sb.AppendLine("            <br/> Access tokens should be included in the Authorization header: <code style='background: #ecf0f1; padding: 4px 8px; border-radius: 4px;'>Authorization: Bearer {token}</code>");
        sb.AppendLine("        </div>");

        // Register Endpoint
        sb.AppendLine("        <h2>1️⃣ User Registration</h2>");
        sb.AppendLine("        <div class='endpoint'>");
        sb.AppendLine("            <span class='method post'>POST</span>");
        sb.AppendLine("            <div class='path'>/api/v1/auth/register</div>");
        sb.AppendLine("            <div class='header'>Creates a new user account in the system.</div>");
        sb.AppendLine("        </div>");

        sb.AppendLine("        <h3>Request Payload:</h3>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"firstName\": \"John\",");
        sb.AppendLine("  \"lastName\": \"Doe\",");
        sb.AppendLine("  \"email\": \"john.doe@example.com\",");
        sb.AppendLine("  \"phoneNumber\": \"+254700000000\",");
        sb.AppendLine("  \"password\": \"SecurePassword123!\"");
        sb.AppendLine("}</div>");

        sb.AppendLine("        <h3>Success Response (200):</h3>");
        sb.AppendLine("        <div class='response'>");
        sb.AppendLine("            <span class='success'>Code 00 - Successful</span>");
        sb.AppendLine("        </div>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"code\": \"00\",");
        sb.AppendLine("  \"message\": \"User registered successfully\",");
        sb.AppendLine("  \"status\": true,");
        sb.AppendLine("  \"data\": {");
        sb.AppendLine("    \"userId\": \"550e8400-e29b-41d4-a716-446655440000\",");
        sb.AppendLine("    \"email\": \"john.doe@example.com\",");
        sb.AppendLine("    \"phoneNumber\": \"+254700000000\"");
        sb.AppendLine("  }");
        sb.AppendLine("}</div>");

        sb.AppendLine("        <h3>Error Response (400):</h3>");
        sb.AppendLine("        <div class='error-response'>");
        sb.AppendLine("            <span class='error'>Code 06 - Email Already Exists</span>");
        sb.AppendLine("        </div>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"code\": \"06\",");
        sb.AppendLine("  \"message\": \"Email address already exists in the system\",");
        sb.AppendLine("  \"status\": false,");
        sb.AppendLine("  \"errors\": [");
        sb.AppendLine("    {");
        sb.AppendLine("      \"field\": \"email\",");
        sb.AppendLine("      \"message\": \"This email is already registered\"");
        sb.AppendLine("    }");
        sb.AppendLine("  ]");
        sb.AppendLine("}</div>");

        // Login Endpoint
        sb.AppendLine("        <h2>2️⃣ User Login</h2>");
        sb.AppendLine("        <div class='endpoint'>");
        sb.AppendLine("            <span class='method post'>POST</span>");
        sb.AppendLine("            <div class='path'>/api/v1/auth/login</div>");
        sb.AppendLine("            <div class='header'>Authenticates user credentials and returns access and refresh tokens.</div>");
        sb.AppendLine("        </div>");

        sb.AppendLine("        <h3>Request Payload:</h3>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"email\": \"john.doe@example.com\",");
        sb.AppendLine("  \"password\": \"SecurePassword123!\"");
        sb.AppendLine("}</div>");

        sb.AppendLine("        <h3>Success Response (200):</h3>");
        sb.AppendLine("        <div class='response'>");
        sb.AppendLine("            <span class='success'>Code 00 - Successful</span>");
        sb.AppendLine("        </div>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"code\": \"00\",");
        sb.AppendLine("  \"message\": \"Login successful\",");
        sb.AppendLine("  \"status\": true,");
        sb.AppendLine("  \"data\": {");
        sb.AppendLine("    \"user\": {");
        sb.AppendLine("      \"id\": \"550e8400-e29b-41d4-a716-446655440000\",");
        sb.AppendLine("      \"email\": \"john.doe@example.com\",");
        sb.AppendLine("      \"firstName\": \"John\",");
        sb.AppendLine("      \"lastName\": \"Doe\"");
        sb.AppendLine("    },");
        sb.AppendLine("    \"accessToken\": \"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\",");
        sb.AppendLine("    \"refreshToken\": \"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\",");
        sb.AppendLine("    \"expiresIn\": 3600");
        sb.AppendLine("  }");
        sb.AppendLine("}</div>");

        // Refresh Token Endpoints
        sb.AppendLine("        <h2>3️⃣ Refresh Access Token (POST)</h2>");
        sb.AppendLine("        <div class='endpoint'>");
        sb.AppendLine("            <span class='method post'>POST</span>");
        sb.AppendLine("            <div class='path'>/api/v1/auth/refresh-token</div>");
        sb.AppendLine("            <div class='header'>Refreshes an expired access token using a refresh token (Body).</div>");
        sb.AppendLine("        </div>");

        sb.AppendLine("        <h3>Request Payload:</h3>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"refreshToken\": \"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\"");
        sb.AppendLine("}</div>");

        sb.AppendLine("        <h3>Success Response (200):</h3>");
        sb.AppendLine("        <div class='response'>");
        sb.AppendLine("            <span class='success'>Code 00 - Successful</span>");
        sb.AppendLine("        </div>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"code\": \"00\",");
        sb.AppendLine("  \"message\": \"Token refreshed successfully\",");
        sb.AppendLine("  \"status\": true,");
        sb.AppendLine("  \"data\": {");
        sb.AppendLine("    \"accessToken\": \"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\",");
        sb.AppendLine("    \"expiresIn\": 3600");
        sb.AppendLine("  }");
        sb.AppendLine("}</div>");

        sb.AppendLine("        <h2>4️⃣ Refresh Access Token (GET)</h2>");
        sb.AppendLine("        <div class='endpoint'>");
        sb.AppendLine("            <span class='method get'>GET</span>");
        sb.AppendLine("            <div class='path'>/api/v1/auth/refresh-token/{refreshToken}</div>");
        sb.AppendLine("            <div class='header'>Refreshes an expired access token using a refresh token (URL Parameter).</div>");
        sb.AppendLine("        </div>");

        sb.AppendLine("        <h3>Request Parameters:</h3>");
        sb.AppendLine("        <table>");
        sb.AppendLine("            <thead><tr><th>Parameter</th><th>Type</th><th>Required</th><th>Description</th></tr></thead>");
        sb.AppendLine("            <tbody>");
        sb.AppendLine("                <tr><td>refreshToken</td><td>string</td><td>Yes</td><td>The refresh token obtained from login</td></tr>");
        sb.AppendLine("            </tbody>");
        sb.AppendLine("        </table>");

        sb.AppendLine("        <h3>Success Response (200):</h3>");
        sb.AppendLine("        <div class='response'>");
        sb.AppendLine("            <span class='success'>Code 00 - Successful</span>");
        sb.AppendLine("        </div>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"code\": \"00\",");
        sb.AppendLine("  \"message\": \"Token refreshed successfully\",");
        sb.AppendLine("  \"status\": true,");
        sb.AppendLine("  \"data\": {");
        sb.AppendLine("    \"accessToken\": \"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\",");
        sb.AppendLine("    \"expiresIn\": 3600");
        sb.AppendLine("  }");
        sb.AppendLine("}</div>");

        // Request Verification Code
        sb.AppendLine("        <h2>5️⃣ Request Verification Code</h2>");
        sb.AppendLine("        <div class='endpoint'>");
        sb.AppendLine("            <span class='method post'>POST</span>");
        sb.AppendLine("            <div class='path'>/api/v1/auth/request-verification-code</div>");
        sb.AppendLine("            <div class='header'>Requests a verification code to be sent to the user's phone or email.</div>");
        sb.AppendLine("        </div>");

        sb.AppendLine("        <h3>Request Payload:</h3>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"phoneNumber\": \"+254700000000\"");
        sb.AppendLine("}</div>");

        sb.AppendLine("        <h3>Success Response (200):</h3>");
        sb.AppendLine("        <div class='response'>");
        sb.AppendLine("            <span class='success'>Code 01 - Processing</span>");
        sb.AppendLine("        </div>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"code\": \"01\",");
        sb.AppendLine("  \"message\": \"Verification code sent successfully\",");
        sb.AppendLine("  \"status\": true,");
        sb.AppendLine("  \"data\": {");
        sb.AppendLine("    \"message\": \"A 6-digit verification code has been sent to your phone\"");
        sb.AppendLine("  }");
        sb.AppendLine("}</div>");

        // Verify Code
        sb.AppendLine("        <h2>6️⃣ Verify Code</h2>");
        sb.AppendLine("        <div class='endpoint'>");
        sb.AppendLine("            <span class='method post'>POST</span>");
        sb.AppendLine("            <div class='path'>/api/v1/auth/verify-code</div>");
        sb.AppendLine("            <div class='header'>Verifies the code sent to the user's phone or email.</div>");
        sb.AppendLine("        </div>");

        sb.AppendLine("        <h3>Request Payload:</h3>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"phoneNumber\": \"+254700000000\",");
        sb.AppendLine("  \"code\": \"123456\"");
        sb.AppendLine("}</div>");

        sb.AppendLine("        <h3>Success Response (200):</h3>");
        sb.AppendLine("        <div class='response'>");
        sb.AppendLine("            <span class='success'>Code 00 - Successful</span>");
        sb.AppendLine("        </div>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"code\": \"00\",");
        sb.AppendLine("  \"message\": \"Code verified successfully\",");
        sb.AppendLine("  \"status\": true,");
        sb.AppendLine("  \"data\": null");
        sb.AppendLine("}</div>");

        // Forgot Password
        sb.AppendLine("        <h2>7️⃣ Forgot Password</h2>");
        sb.AppendLine("        <div class='endpoint'>");
        sb.AppendLine("            <span class='method post'>POST</span>");
        sb.AppendLine("            <div class='path'>/api/v1/auth/forgot-password</div>");
        sb.AppendLine("            <div class='header'>Initiates the password reset process by sending a reset link or code.</div>");
        sb.AppendLine("        </div>");

        sb.AppendLine("        <h3>Request Payload:</h3>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"email\": \"john.doe@example.com\"");
        sb.AppendLine("}</div>");

        sb.AppendLine("        <h3>Success Response (200):</h3>");
        sb.AppendLine("        <div class='response'>");
        sb.AppendLine("            <span class='success'>Code 01 - Processing</span>");
        sb.AppendLine("        </div>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"code\": \"01\",");
        sb.AppendLine("  \"message\": \"Password reset instructions have been sent to your email\",");
        sb.AppendLine("  \"status\": true,");
        sb.AppendLine("  \"data\": null");
        sb.AppendLine("}</div>");

        // Restore Password
        sb.AppendLine("        <h2>8️⃣ Restore Password</h2>");
        sb.AppendLine("        <div class='endpoint'>");
        sb.AppendLine("            <span class='method post'>POST</span>");
        sb.AppendLine("            <div class='path'>/api/v1/auth/restore-password</div>");
        sb.AppendLine("            <div class='header'>Completes the password reset process by setting a new password.</div>");
        sb.AppendLine("        </div>");

        sb.AppendLine("        <h3>Request Payload:</h3>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"email\": \"john.doe@example.com\",");
        sb.AppendLine("  \"resetCode\": \"RESET123456\",");
        sb.AppendLine("  \"newPassword\": \"NewSecurePassword456!\"");
        sb.AppendLine("}</div>");

        sb.AppendLine("        <h3>Success Response (200):</h3>");
        sb.AppendLine("        <div class='response'>");
        sb.AppendLine("            <span class='success'>Code 00 - Successful</span>");
        sb.AppendLine("        </div>");
        sb.AppendLine("        <div class='code-block'>{");
        sb.AppendLine("  \"code\": \"00\",");
        sb.AppendLine("  \"message\": \"Password has been reset successfully\",");
        sb.AppendLine("  \"status\": true,");
        sb.AppendLine("  \"data\": null");
        sb.AppendLine("}</div>");

        sb.AppendLine("        <div class='note'>");
        sb.AppendLine("            <strong>🔒 Security Notes:</strong>");
        sb.AppendLine("            <ul>");
        sb.AppendLine("                <li>Always use HTTPS for authentication endpoints</li>");
        sb.AppendLine("                <li>Access tokens expire in 3600 seconds (1 hour)</li>");
        sb.AppendLine("                <li>Refresh tokens should be stored securely on the client</li>");
        sb.AppendLine("                <li>Verification codes expire after 10 minutes</li>");
        sb.AppendLine("                <li>Failed login attempts are rate-limited to prevent brute force attacks</li>");
        sb.AppendLine("            </ul>");
        sb.AppendLine("        </div>");

        sb.AppendLine("        <div class='footer'>");
        sb.AppendLine("            <p>API Docs v1.0 | © 2026 Coronation Insurance Kenya</p>");
        sb.AppendLine("            <p><a href='/api/v1/documentation/response-codes' target='_blank'>View Response Codes</a> | <a href='/api/v1/documentation/response-codes/json' target='_blank'>JSON Format</a></p>");
        sb.AppendLine("        </div>");
        sb.AppendLine("    </div>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        return sb.ToString();
    }

/// <summary>
/// Generates a JSON documentation object for authentication endpoints, including endpoint details, request/response examples, and security notes. This can be used for programmatic access to the API documentation or integration with tools that consume JSON docs.  
/// </summary>
/// <returns>The JSON documentation as a string.</returns>
    public string GenerateJson()
    {
        object[] endpoints = new object[]
        {
            new { Method = "POST", Path = "/api/v1/auth/register", Name = "User Registration", Description = "Creates a new user account in the system." },
            new { Method = "POST", Path = "/api/v1/auth/login", Name = "User Login", Description = "Authenticates user credentials and returns access and refresh tokens." },
            new { Method = "POST", Path = "/api/v1/auth/refresh-token", Name = "Refresh Access Token (Body)", Description = "Refreshes an expired access token using a refresh token (sent in request body)." },
            new { Method = "GET", Path = "/api/v1/auth/refresh-token/{refreshToken}", Name = "Refresh Access Token (URL)", Description = "Refreshes an expired access token using a refresh token (sent as URL parameter)." },
            new { Method = "POST", Path = "/api/v1/auth/request-verification-code", Name = "Request Verification Code", Description = "Requests a verification code to be sent to the user's phone or email." },
            new { Method = "POST", Path = "/api/v1/auth/verify-code", Name = "Verify Code", Description = "Verifies the code sent to the user's phone or email." },
            new { Method = "POST", Path = "/api/v1/auth/forgot-password", Name = "Forgot Password", Description = "Initiates the password reset process by sending a reset link or code." },
            new { Method = "POST", Path = "/api/v1/auth/restore-password", Name = "Restore Password", Description = "Completes the password reset process by setting a new password." }
        };

        return System.Text.Json.JsonSerializer.Serialize(new
        {
            Title = "Authentication Integration Guide",
            Version = "1.0",
            LastUpdated = DateTime.UtcNow,
            BaseUrl = "https://api.example.com",
            Endpoints = endpoints,
            Headers = new { ContentType = "application/json", Authorization = "Bearer {accessToken}" },
            Security = new
            {
                AccessTokenExpiration = "3600 seconds (1 hour)",
                VerificationCodeExpiration = "600 seconds (10 minutes)",
                RateLimiting = "Enabled on login endpoint (max 5 attempts per 15 minutes)"
            }
        }, CachedJsonOptions);
    }

    private static readonly JsonSerializerOptions CachedJsonOptions = new JsonSerializerOptions { WriteIndented = true };
}
