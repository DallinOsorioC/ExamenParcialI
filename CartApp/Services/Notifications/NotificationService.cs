using CartApp.Models;
using CartApp.Services.Notify.interfaces;
using CartApp.Settings.interfaces;

namespace CartApp.Services.Notify
{
    public class NotificationService : INotificationService
    {
        private readonly IEmailSender _mailer;
        private readonly IReceiptPrinter _printer;
        private readonly IReceiptFormatter _formatter;
        private readonly IConfigsDTO _config;

        public NotificationService(
            IEmailSender mailer,
            IReceiptPrinter printer,
            IReceiptFormatter formatter,
            IConfigsDTO config)
        {
            _mailer = mailer;
            _printer = printer;
            _formatter = formatter;
            _config = config;
        }

        public void PrintConsoleReceipt(ReceiptsDataDTO data)
        {
            var formatted = _formatter.Format(data);
            _printer.Print(formatted);
        }

        public void SendEmailReceipt(ReceiptsDataDTO data)
        {
            var emailBody = _formatter.Format(data);
            _mailer.Send(_config.EmailRecipient, _config.EmailSubjectLine, emailBody);
        }
    }
}
