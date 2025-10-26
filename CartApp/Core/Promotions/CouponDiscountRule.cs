using CartApp.Core.Discounts.Interfaces;
using CartApp.Models;
using CartApp.Settings.interfaces;

namespace CartApp.Core.Discounts
{
    public class CouponDiscountRule : IDiscountRule
    {
        private readonly IConfigsDTO _config;

        public CouponDiscountRule(IConfigsDTO config)
        {
            _config = config;
        }

        public decimal CalculateDiscount(decimal subtotal, DiscountsDTO discountContext)
        {
            if (!string.IsNullOrWhiteSpace(discountContext.CouponCode) &&
                discountContext.CouponCode.Trim().ToUpperInvariant() == "PROMO10")
            {
                return subtotal * _config.PromoDiscountAmount;
            }

            return 0m;
        }
    }
}
