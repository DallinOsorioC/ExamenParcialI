using CartApp.Models;

namespace CartApp.Services.Notify.interfaces
{
    public interface IReceiptFormatter
    {
        string Format(ReceiptsDataDTO receipt);
    }
}
