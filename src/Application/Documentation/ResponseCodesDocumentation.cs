using System.Text;

namespace Application.Documentation;
/// <summary>
/// Generates documentation for API response codes and their meanings
/// </summary>
public class ResponseCodesDocumentation
{
    /// <summary>
    /// Generates an HTML documentation page for API response codes, categorizing them into success, domain errors, and HTTP errors, with descriptions for each code.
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
        sb.AppendLine("    <title>Response Codes Documentation</title>");
        sb.AppendLine("    <style>");
        sb.AppendLine("        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 40px; background: #f5f5f5; }");
        sb.AppendLine("        .container { max-width: 1200px; margin: 0 auto; background: white; padding: 40px; border-radius: 8px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }");
        sb.AppendLine("        h1 { color: #2c3e50; border-bottom: 3px solid #000000; padding-bottom: 10px; }");
        sb.AppendLine("        h2 { color: #34495e; margin-top: 30px; border-left: 4px solid #000000; padding-left: 15px; }");
        sb.AppendLine("        table { width: 100%; border-collapse: collapse; margin: 20px 0; }");
        sb.AppendLine("        th { background: #000000; color: white; padding: 12px; text-align: left; font-weight: 600; }");
        sb.AppendLine("        td { padding: 12px; border-bottom: 1px solid #ecf0f1; }");
        sb.AppendLine("        tr:hover { background: #f8f9fa; }");
        sb.AppendLine("        .code { font-family: 'Courier New', monospace; background: #ecf0f1; padding: 4px 8px; border-radius: 4px; font-weight: bold; }");
        sb.AppendLine("        .success { color: #27ae60; }");
        sb.AppendLine("        .error { color: #e74c3c; }");
        sb.AppendLine("        .http-error { color: #e67e22; }");
        sb.AppendLine("        .description { color: #7f8c8d; font-size: 0.95em; line-height: 1.6; }");
        sb.AppendLine("        .footer { margin-top: 40px; padding-top: 20px; border-top: 1px solid #ecf0f1; color: #7f8c8d; text-align: center; }");
        sb.AppendLine("    </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("    <div class='container'>");
        sb.AppendLine("        <h1>🔰 API Docs - Response Codes Documentation</h1>");
        //sb.AppendLine($"        <p><strong>Last Updated:</strong> {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC</p>");
        
        // Parse and categorize codes
        var numericCodes = ResponseStatusCode.List
            .Where(c => int.TryParse(c.ResponseCode, out _))
            .OrderBy(c => c.ResponseCode)
            .ToList();

        var successCodes = numericCodes.Where(c => int.Parse(c.ResponseCode, System.Globalization.CultureInfo.InvariantCulture) <= 1).ToList();
        var domainCodes = numericCodes.Where(c =>
            int.Parse(c.ResponseCode, System.Globalization.CultureInfo.InvariantCulture) >= 2 &&
            int.Parse(c.ResponseCode, System.Globalization.CultureInfo.InvariantCulture) < 400).ToList();
        var httpErrorCodes = numericCodes.Where(c => int.Parse(c.ResponseCode, System.Globalization.CultureInfo.InvariantCulture) >= 400).ToList();

        // Get dynamic domain code range
        int maxDomainCode = domainCodes.Any() ? int.Parse(domainCodes.Max(c => c.ResponseCode)!, System.Globalization.CultureInfo.InvariantCulture) : 19;
        int minDomainCode = domainCodes.Any() ? int.Parse(domainCodes.Min(c => c.ResponseCode)!, System.Globalization.CultureInfo.InvariantCulture) : 2;
        
        // Success Codes
        sb.AppendLine("        <h2>✅ Success Response Codes (00-01)</h2>");
        sb.AppendLine("        <table>");
        sb.AppendLine("            <thead><tr><th>Code</th><th>Name</th><th>Value</th><th>Description</th></tr></thead>");
        sb.AppendLine("            <tbody>");
        foreach (ResponseStatusCode code in successCodes)
        {
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                <tr class='success'>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td><span class='code'>{code.ResponseCode}</span></td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td><strong>{code.Name}</strong></td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td>{code.Value}</td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td class='description'>{GetDescription(code.Name)}</td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                </tr>");
        }
        
        sb.AppendLine("            </tbody>");
        sb.AppendLine("        </table>");
        
        // Domain Errors (Auto-updated based on actual codes)
        sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"        <h2>⚠️ Domain-Specific Error Codes ({minDomainCode:D2}-{maxDomainCode:D2})</h2>");
        sb.AppendLine("        <table>");
        sb.AppendLine("            <thead><tr><th>Code</th><th>Name</th><th>Value</th><th>Description</th></tr></thead>");
        sb.AppendLine("            <tbody>");
        foreach (ResponseStatusCode code in domainCodes)
        {
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                <tr class='error'>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td><span class='code'>{code.ResponseCode}</span></td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td><strong>{code.Name}</strong></td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td>{code.Value}</td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td class='description'>{GetDescription(code.Name)}</td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                </tr>");
        }
        
        sb.AppendLine("            </tbody>");
        sb.AppendLine("        </table>");
        
        // HTTP Errors
        sb.AppendLine("        <h2>🔴 HTTP Standard Error Codes (4xx-5xx)</h2>");
        sb.AppendLine("        <table>");
        sb.AppendLine("            <thead><tr><th>Code</th><th>Name</th><th>Value</th><th>Description</th></tr></thead>");
        sb.AppendLine("            <tbody>");
        foreach (ResponseStatusCode code in httpErrorCodes)
        {
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                <tr class='http-error'>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td><span class='code'>{code.ResponseCode}</span></td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td><strong>{code.Name}</strong></td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td>{code.Value}</td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                    <td class='description'>{GetDescription(code.Name)}</td>");
            sb.AppendLine(System.Globalization.CultureInfo.InvariantCulture, $"                </tr>");
        }
        
        sb.AppendLine("            </tbody>");
        sb.AppendLine("        </table>");
        
        sb.AppendLine("        <div class='footer'>");
        sb.AppendLine("            <p>API Docs v1.0 | © 2026 Coronation Insurance Kenya</p>");
        sb.AppendLine("            <p><a href='/api/v1/documentation/response-codes/json' target='_blank'>View as JSON</a> | <a href='/api/v1/documentation/integration/auth' target='_blank'>Auth Integration Guide</a></p>");
        sb.AppendLine("        </div>");
        sb.AppendLine("    </div>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");
        
        return sb.ToString();
    }

    /// <summary>
    /// Generates a JSON documentation object for API response codes, including code details, categories, and descriptions.
    /// </summary>
    /// <returns>The JSON documentation as a string.</returns>

    private static readonly System.Text.Json.JsonSerializerOptions CachedJsonOptions = new System.Text.Json.JsonSerializerOptions { WriteIndented = true };

    public string GenerateJson()
    {
        var codes = ResponseStatusCode.List.Select(code => new
        {
            code.Name,
            code.Value,
            Code = code.ResponseCode,
            Category = GetCategory(code.ResponseCode),
            Description = GetDescription(code.Name)
        }).OrderBy(c => int.Parse(c.Code, System.Globalization.CultureInfo.InvariantCulture)).ToList();

        return System.Text.Json.JsonSerializer.Serialize(new
        {
            Title = "API Docs - Response Codes",
            Version = "1.0",
            LastUpdated = DateTime.UtcNow,
            Codes = codes
        }, CachedJsonOptions);
    }

    private string GetCategory(string responseCode)
    {
        if (int.TryParse(responseCode, out int code))
        {
            if (code <= 1)
            {
                return "Success";
            }
            if (code >= 2 && code < 400)
            {
                return "Domain Error";
            }
            if (code >= 400 && code < 500)
            {
                return "Client Error";
            }
            if (code >= 500)
            {
                return "Server Error";
            }
        }
        return "Unknown";
    }

    private string GetDescription(string name)
    {
        return name switch
        {
            "Successful" => "Operation completed successfully. The request was processed without errors.",
            "Processing" => "Operation is being processed. The request has been accepted and is being handled asynchronously.",
            "Failed" => "Operation failed. The request could not be completed due to an error.",
            
            "ValidationError" => "Request validation failed. One or more fields did not pass validation rules.",
            "EmailAlreadyExist" => "Email address already exists. Another user is already registered with this email.",
            "EmailNotVerified" => "Email address is not verified. Please verify your email before continuing.",
            "PhoneNumberNotVerified" => "Phone number is not verified. Please complete phone verification before continuing.",
            "PhoneNumberAlreadyExist" => "Phone number already exists. Another user is already registered with this phone number.",
            "RoleAlreadyExists" => "Role already exists. A role with this name already exists in the system.",
            "InvalidCredentials" => "Invalid login credentials. The email/username or password is incorrect.",
            "UserNotFound" => "User not found. No user exists with the provided identifier.",
            "AgentNotFound" => "Agent not found. No agent exists with the provided identifier.",
            "UserInactive" => "User account is inactive. The account has been deactivated and cannot perform operations.",
            "InActiveUser" => "User account is inactive. The user account has been deactivated.",
            "InActiveAgent" => "Agent account is inactive. The agent account has been deactivated.",
            "VerificationCodeExpired" => "Verification code has expired. The code is no longer valid and a new one must be requested.",
            "InvalidVerificationCode" => "Invalid verification code. The provided code does not match or has already been used.",
            "InvalidOrExpiredToken" => "Authentication token has expired. A new token must be obtained through re-authentication or password reset.",
            "RefreshTokenNotFound" => "Refresh token not found. The refresh token does not exist or has been revoked.",
            "PasswordResetFailed" => "Password reset operation failed. Unable to complete the password reset request.",
            "PasswordChangeFailed" => "Password change operation failed. Unable to change the password with the provided credentials.",
            "PasswordChangedSuccessfully" => "Password changed successfully. Your password has been updated and all existing tokens have been invalidated.",
            "InsufficientPermissions" => "Insufficient permissions. The authenticated user does not have the required role or permission.",
            "PasswordResetEmailSent" => "Password reset email sent. If an account exists with this email, a reset link has been sent.",
            "AccountLocked" => "Account is locked due to multiple failed login attempts. Try again after the lockout period expires.",
            "DuplicateTransaction" => "Duplicate transaction detected. This transaction may have already been processed. Check the transaction reference or payment ID.",
            "PolicyNotFound" => "Policy not found. No insurance policy exists with the provided identifier.",
            "PolicyHolderNotFound" => "Policy holder not found. No policy holder exists for the provided details.",
            "ClaimNotFound" => "Claim not found. No claim exists with the provided identifier.",
            "DischargeVoucherNotIssued" => "Discharge voucher not issued. The discharge voucher has not been issued for this claim.",
            "PayoutNotFound" => "Payout not found. No payout record exists with the provided identifier.",
            "PaymentNotFound" => "Payment not found. No payment record exists with the provided identifier.",
            "ProductNotFound" => "Product not found. No insurance product exists with the provided identifier.",
            "QuoteNotFound" => "Quote not found. No quote record exists with the provided identifier.",
            "CoverageAmountBelowMinimum" => "Coverage amount is below the product's minimum allowed value. Increase the coverage amount to meet the product's minimum requirement.",
            "CoverageAmountExceedsMaximum" => "Coverage amount exceeds the product's maximum allowed value. Reduce the coverage amount to be within the product's maximum limit.",
            "EmailConfirmed" => "Email confirmed successfully. The account email verification process is complete.",
            "EmailAlreadyConfirmed" => "Email is already confirmed. No further action is required.",
            "RecordNotFound" => "Record not found. The requested record does not exist in the system.",
            
            "BadRequest" => "Bad request. The request syntax is invalid or contains malformed data.",
            "Unauthorized" => "Unauthorized access. Authentication is required or has failed.",
            "ProviderAuthorizationError" => "Provider authorization failed. External service authentication encountered an error.",
            "Forbidden" => "Forbidden. The authenticated user does not have permission to access this resource.",
            "ResourceNotFoundError" => "Resource not found. The requested resource does not exist.",
            "Conflict" => "Conflict. The request conflicts with the current state of the resource.",
            
            "InternalServerError" => "Internal server error. An unexpected error occurred on the server.",
            "ServiceUnavailable" => "Service unavailable. The service is temporarily unavailable due to maintenance or overload.",
            
            _ => "No description available."
        };
    }
}
