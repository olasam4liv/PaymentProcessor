namespace SharedKernel.Interfaces;

/// <summary>
/// Interface for enqueueing background jobs via Hangfire
/// </summary>
public interface IBackgroundJobService
{
    /// <summary>
    /// Enqueue an SMS sending job
    /// </summary>
    string EnqueueSendSms(string phoneNumber, string message);

    /// <summary>
    /// Enqueue a Paystack webhook processing job
    /// </summary>
    string EnqueueProcessPaystackWebhook(string webhookJson);

    /// <summary>
    /// Enqueue a bank synchronization job
    /// </summary>
    string EnqueueSyncBanks();


    /// <summary>
    /// Enqueue an email sending job with pre-rendered HTML
    /// </summary>
    string EnqueueSendEmail(string toEmail, string subject, string htmlBody, string? cc= null);

    /// <summary>
    /// Enqueue an email sending job using template name and replacements
    /// </summary>
    string EnqueueSendEmailFromTemplate(string toEmail, string subject, string templateName, Dictionary<string, string> replacements, string? cc= null);


}
