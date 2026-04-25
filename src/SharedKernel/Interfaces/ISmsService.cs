namespace SharedKernel.Interfaces;

public interface ISmsService
{
        /// <summary>
        /// Send an SMS message to the specified phone number.
        /// </summary>
        /// <param name="phoneNumber">The recipient's phone number.</param>
        /// <param name="message">The message content to send.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task SendSmsAsync(string phoneNumber, string message);
    
}
