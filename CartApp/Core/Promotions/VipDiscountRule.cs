using CartApp.Core.Discounts.Interfaces;
using CartApp.Models;
using CartApp.Settings.interfaces;

namespace CartApp.Core.Discounts
{
    public class VipDiscountRule : IDiscountRule
    {
        private readonly IConfigsDTO _config;

        public VipDiscountRule(IConfigsDTO config)
        {
            _config = config;
        }

        public decimal CalculateDiscount(decimal subtotal, DiscountsDTO discountContext)
        {
            if (discountContext.VipStatus)
            {
                return subtotal * _config.VipBonusRate;
            }

            return 0m;
        }
    }
}
