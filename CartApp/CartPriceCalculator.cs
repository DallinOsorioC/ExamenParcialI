using CartApp.Core.Calcs;
using CartApp.Core.Calcs.Interfaces;
using CartApp.Core.Discounts;
using CartApp.Core.Discounts.Interfaces;

using CartApp.Models;

using CartApp.Services.Loggin;
using CartApp.Services.Notify;
using CartApp.Services.Notify.interfaces;

using CartApp.Settings;

namespace CartApp
{
    public class CartPriceCalculator
    {
        // Cargo las interfaces con los contratos de funcionalidad abstraidos
        private readonly ILogger _log;
        private readonly ICartValidator _cartValidator;
        private readonly ISubtotalCalculator _calcSubtotal;
        private readonly IDiscountCalculator _calcDiscount;
        private readonly IShippingCalculator _calcShipping;
        private readonly ISurchargeCalculator _calcFragileSurcharge;
        private readonly IIVACalculator _calcIva;
        private readonly INotificationService _notifier;

        public CartPriceCalculator()
        {
            var config = new ConfigsReader();
            _log = new ConsoleLogger();
            _cartValidator = new CartValidator();
            _calcSubtotal = new SubtotalCalculator();
            _calcShipping = new ShippingCalculator(config);
            _calcFragileSurcharge = new FragileSurchargeCalculator(config);
            _calcIva = new IVACalculator(config);

            var discountPolicies = new List<IDiscountRule>
            {
                new VipDiscountRule(config),
                new CouponDiscountRule(config)
            };
            _calcDiscount = new DiscountCalculator(discountPolicies);

            var emailSender = new EmailSender();
            var printer = new ReceiptPrinter();
            var formatter = new ReceiptFormatter();

            _notifier = new NotificationService(emailSender, printer, formatter, config);
        }

        public decimal CalculateTotal(List<Item> items, string? coupon, bool isVip, bool emailReceipt)
        {
            _log.Info("Inicio de cálculo de carrito.");
            try
            {
                _cartValidator.Validate(items);
            }
            catch (ArgumentException ex)
            {
                _log.Error(ex.Message);
                throw;
            }

            if (items == null || items.Count == 0)
            {
                _log.Info("Carrito vacío: total = 0.");
                return 0m;
            }

            decimal baseAmount = _calcSubtotal.Calculate(items);

            var discountsDto = new DiscountsDTO(items, coupon, isVip);
            decimal discountAmount = _calcDiscount.Calculate(baseAmount, discountsDto);

            decimal afterDiscount = baseAmount - discountAmount;

            decimal shippingCost = _calcShipping.Calculate(baseAmount);
            decimal fragileFee = _calcFragileSurcharge.Calculate(items);
            decimal vatAmount = _calcIva.Calculate(afterDiscount);

            decimal grandTotal = afterDiscount + shippingCost + fragileFee + vatAmount;

            var receiptDto = new ReceiptsDataDTO(
                Subtotal: baseAmount,
                Total: grandTotal,
                Discount: discountAmount,
                Vat: vatAmount,
                Shipping: shippingCost,
                Fragile: fragileFee,
                Items: items
            );


            _notifier.PrintConsoleReceipt(receiptDto);

            if (emailReceipt)
            {
                _notifier.SendEmailReceipt(receiptDto);
            }

            _log.Info($"Fin de cálculo. Total: Q{grandTotal:F2}");
            return grandTotal;
        }
    }
}
