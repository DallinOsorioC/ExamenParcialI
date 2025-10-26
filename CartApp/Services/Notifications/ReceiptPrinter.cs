using CartApp.Models;
using CartApp.Services.Notify.interfaces;
using CartApp.Settings;

namespace CartApp.Services.Notify
{
    public class ReceiptPrinter : IReceiptPrinter
    { 
        public void Print(string receiptText)
        {
            Console.WriteLine("\n========== RECIBO ==========");
            Console.WriteLine(receiptText);
            Console.WriteLine("==============================\n");
        } 
    }
}
