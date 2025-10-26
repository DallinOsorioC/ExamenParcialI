using System.Text;
using CartApp.Models;
using CartApp.Services.Notify.interfaces;

namespace CartApp.Services.Notify
{
    public class ReceiptFormatter : IReceiptFormatter
    {
        public string Format(ReceiptsDataDTO receipt)
        {
            var sb = new StringBuilder();
            sb.AppendLine("RECIBO DE COMPRA");

            foreach (var item in receipt.Items)
            {
                sb.AppendLine($"- {item.Name}  Q{item.Price:F2}{(item.IsFragile ? " (Frágil)" : "")}");
            }

            sb.AppendLine($"Subtotal: Q{receipt.Subtotal:F2}");
            sb.AppendLine($"Descuento: -Q{receipt.Discount:F2}");
            sb.AppendLine($"IVA: Q{receipt.Vat:F2}");
            sb.AppendLine($"Envío: Q{receipt.Shipping:F2}");
            sb.AppendLine($"Recargo frágil: Q{receipt.Fragile:F2}");
            sb.AppendLine($"TOTAL: Q{receipt.Total:F2}");

            return sb.ToString();
        }
    }
}
