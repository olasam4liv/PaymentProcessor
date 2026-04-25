
using MassTransit;
using SharedKernel.Interfaces;

namespace Infrastructure.BackgroundJobs;

public class MassTransitBackgroundJobService : IBackgroundJobService
{
    private readonly IPublishEndpoint _publishEndpoint;
    // This implementation uses MassTransit to publish messages to a message broker (e.g., RabbitMQ, Azure Service Bus).
    // Each method publishes a specific message type that corresponds to the background job to be processed by a consumer.
    /// <summary>
    /// This implementation uses MassTransit to publish messages to a message broker (e.g., RabbitMQ, Azure Service Bus).
    /// </summary>
    /// <param name="publishEndpoint"></param>
    public MassTransitBackgroundJobService(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task EnqueueEmailAsync(string to, string subject, string body)
    {
        await _publishEndpoint.Publish(new EmailJobMessage { To = to, Subject = subject, Body = body });
    }

    public string EnqueueSendSms(string phoneNumber, string message)
    {
        throw new NotImplementedException();
    }

    public string EnqueueProcessPaystackWebhook(string webhookJson)
    {
        throw new NotImplementedException();
    }

    public string EnqueueSyncBanks()
    {
        throw new NotImplementedException();
    }

    public string EnqueueSyncPoliciesStatus()
    {
        throw new NotImplementedException();
    }

    public string EnqueueDeleteMedia(Guid mediaId)
    {
        throw new NotImplementedException();
    }

    public string EnqueueSendEmail(string toEmail, string subject, string htmlBody, string? cc = null)
    {
        throw new NotImplementedException();
    }

    public string EnqueueSendEmailFromTemplate(string toEmail, string subject, string templateName, Dictionary<string, string> replacements,
        string? cc = null)
    {
        throw new NotImplementedException();
    }

    public string EnqueueGeneratePolicyCertificate(Guid policyId, string userId)
    {
        throw new NotImplementedException();
    }

    public string EnqueueSendPolicyCertificate(Guid policyId)
    {
        throw new NotImplementedException();
    }
}

public record  EmailJobMessage
{
    public string To { get; init; } = default!;
    public string Subject { get; init; } = null!;
    public string Body { get; init; } = null!;
}
