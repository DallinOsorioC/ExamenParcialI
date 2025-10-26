using CartApp.Models;

namespace CartApp.Services.Notify.interfaces
{
    public interface INotificationService
    {
        void SendEmailReceipt(ReceiptsDataDTO receipt);
        void PrintConsoleReceipt(ReceiptsDataDTO receipt);
    }
}
