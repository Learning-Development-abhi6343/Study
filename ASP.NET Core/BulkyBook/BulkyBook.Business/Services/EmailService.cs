using BulkyBook.Business.IServices;
using Mailjet.Client;
using Mailjet.Client.TransactionalEmails;
using Microsoft.Extensions.Configuration;

namespace BulkyBook.Business.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;
        private readonly string _secretKey;
        private readonly string _senderEmail;
        private readonly string _senderName;

        public EmailService(IConfiguration configuration)
        {
            this._configuration = configuration;
            this._apiKey = this._configuration["Mailjet:ApiKey"]!;
            this._secretKey = this._configuration["Mailjet:SecretKey"]!;
            this._senderEmail = this._configuration["Mailjet:SenderEmail"]!;
            this._senderName = this._configuration["Mailjet:SenderName"]!;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string htmlContent)
        {
            try
            {
                var client = new MailjetClient(this._apiKey, this._secretKey);
                var email = new TransactionalEmailBuilder().WithFrom(new(this._senderEmail, this._senderName)).WithTo(new SendContact(toEmail)).WithSubject(subject).WithHtmlPart(htmlContent).Build();
                var response = await client.SendTransactionalEmailAsync(email);

                if (response.Messages?.Length > 0)
                {
                    var message = response.Messages[0];
                    return message.Status == "success";
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> SendOrderConfirmationEmailAsync(string toEmail, int orderId, decimal orderTotal)
        {
            var subject = $"Order Confirmation #{orderId} - BulkyBook";

            // Simple HTML email to demonstrate email functionality
            var htmlContent = $@"
                <h1>Thank you for your order!</h1>
                <p>Your order has been placed successfully.</p>
                <hr />
                <p><strong>Order Number:</strong> {orderId}</p>
                <p><strong>Order Date:</strong> {DateTime.Now:MMMM dd, yyyy}</p>
                <p><strong>Total Amount:</strong> {orderTotal:C}</p>
                <hr />
                <p>Thank you for shopping with BulkyBook!</p>
                <p>- The BulkyBook Team</p>";

            return await SendEmailAsync(toEmail, subject, htmlContent);
        }
    }
}
