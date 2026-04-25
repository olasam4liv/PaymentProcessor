using Hangfire;
using Microsoft.Extensions.Logging;
using SharedKernel.Interfaces;

namespace Infrastructure.Services;

/// <summary>
/// Simplified Hangfire-based background job service implementation.
/// This implementation keeps signatures required by IBackgroundJobService but avoids
/// strong coupling to domain types so the project compiles. Replace or extend the
/// job handler methods with real logic as you add domain services.
/// </summary>
public class HangfireJobService : IBackgroundJobService
{
    private readonly ILogger<HangfireJobService> _logger;

    public HangfireJobService(ILogger<HangfireJobService> logger)
    {
        _logger = logger;
    }

    public string EnqueueSendSms(string phoneNumber, string message)
    {
        try
        {
            return BackgroundJob.Enqueue(() => SendSmsJob(phoneNumber, message));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JobStorage"))
        {
            _logger.LogWarning(ex, "Hangfire not initialized, executing SMS job synchronously");
            _ = Task.Run(async () => await SendSmsJob(phoneNumber, message));
            return "sync-execution";
        }
    }

    public string EnqueueProcessPaystackWebhook(string webhookJson)
    {
        try
        {
            return BackgroundJob.Enqueue(() => ProcessPaystackWebhookJob(webhookJson));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JobStorage"))
        {
            _logger.LogWarning(ex, "Hangfire not initialized, executing webhook job synchronously");
            _ = Task.Run(async () => await ProcessPaystackWebhookJob(webhookJson));
            return "sync-execution";
        }
    }

    public string EnqueueSyncBanks()
    {
        try
        {
            return BackgroundJob.Enqueue(() => SyncBanksJob());
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JobStorage"))
        {
            _logger.LogWarning(ex, "Hangfire not initialized, executing sync banks job synchronously");
            _ = Task.Run(async () => await SyncBanksJob());
            return "sync-execution";
        }
    }

   

    

    public string EnqueueSendEmail(string toEmail, string subject, string htmlBody, string? cc = null)
    {
        try
        {
            return BackgroundJob.Enqueue(() => SendEmailJob(toEmail, subject, htmlBody, cc));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JobStorage"))
        {
            _logger.LogWarning(ex, "Hangfire not initialized, executing email job synchronously");
            _ = Task.Run(async () => await SendEmailJob(toEmail, subject, htmlBody, cc));
            return "sync-execution";
        }
    }

    public string EnqueueSendEmailFromTemplate(string toEmail, string subject, string templateName, Dictionary<string, string> replacements, string? cc = null)
    {
        try
        {
            return BackgroundJob.Enqueue(() => SendEmailFromTemplateJob(toEmail, subject, templateName, replacements, cc));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JobStorage"))
        {
            _logger.LogWarning(ex, "Hangfire not initialized, executing email from template job synchronously");
            _ = Task.Run(async () => await SendEmailFromTemplateJob(toEmail, subject, templateName, replacements, cc));
            return "sync-execution";
        }
    }

    public string EnqueueGeneratePolicyCertificate(Guid policyId, string userId)
    {
        try
        {
            return BackgroundJob.Enqueue(() => GeneratePolicyCertificateJob(policyId, userId));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JobStorage"))
        {
            _logger.LogWarning(ex, "Hangfire not initialized, executing certificate generation job synchronously");
            _ = Task.Run(async () => await GeneratePolicyCertificateJob(policyId, userId));
            return "sync-execution";
        }
    }

    public string EnqueueSendPolicyCertificate(Guid policyId)
    {
        try
        {
            return BackgroundJob.Enqueue(() => SendPolicyCertificateJob(policyId));
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("JobStorage"))
        {
            _logger.LogWarning(ex, "Hangfire not initialized, executing certificate send job synchronously");
            _ = Task.Run(async () => await SendPolicyCertificateJob(policyId));
            return "sync-execution";
        }
    }

    // Job handler implementations - simplified to log actions and avoid domain coupling.
    public Task SendSmsJob(string phoneNumber, string message)
    {
        _logger.LogInformation("SendSmsJob invoked for {PhoneNumber} with message length {Len}", phoneNumber, message?.Length ?? 0);
        // SMS provider is intentionally not wired for payment-processor-only scope.
        return Task.CompletedTask;
    }

    public Task ProcessPaystackWebhookJob(string webhookJson)
    {
        _logger.LogInformation("ProcessPaystackWebhookJob invoked; payload length: {Len}", webhookJson?.Length ?? 0);
        return Task.CompletedTask;
    }

    public Task SyncBanksJob()
    {
        _logger.LogInformation("SyncBanksJob invoked");
        return Task.CompletedTask;
    }

    public Task SyncPoliciesStatusJob()
    {
        _logger.LogInformation("SyncPoliciesStatusJob invoked");
        return Task.CompletedTask;
    }

    public Task DeleteMediaJob(Guid mediaId)
    {
        _logger.LogInformation("DeleteMediaJob invoked for MediaId {MediaId}", mediaId);
        return Task.CompletedTask;
    }

    public Task SendEmailJob(string toEmail, string subject, string htmlBody, string? cc = null)
    {
        _logger.LogInformation("SendEmailJob invoked for {To}", toEmail);

        // Email service was intentionally removed for payment-processor-only scope.
        return Task.CompletedTask;
    }

    public Task SendEmailFromTemplateJob(string toEmail, string subject, string templateName, Dictionary<string, string> replacements, string? cc = null)
    {
        _logger.LogInformation("SendEmailFromTemplateJob invoked for {To} using template {Template}", toEmail, templateName);
        return Task.CompletedTask;
    }

    public Task GeneratePolicyCertificateJob(Guid policyId, string userId)
    {
        _logger.LogInformation("GeneratePolicyCertificateJob invoked for PolicyId {PolicyId} by User {UserId}", policyId, userId);
        return Task.CompletedTask;
    }

    public Task SendPolicyCertificateJob(Guid policyId)
    {
        _logger.LogInformation("SendPolicyCertificateJob invoked for PolicyId {PolicyId}", policyId);
        return Task.CompletedTask;
    }
}
