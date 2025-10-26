using CartApp.Core.Calcs.Interfaces;
using CartApp.Settings.interfaces;

namespace CartApp.Core.Calcs
{
    public class ShippingCalculator : IShippingCalculator
    {
        private readonly IConfigsDTO _config;

        public ShippingCalculator(IConfigsDTO config)
        {
            _config = config;
        }

        public decimal Calculate(decimal cartSubtotal)
        {
            return cartSubtotal < _config.FreeShippingMinAmount
                ? _config.ShippingFeeBelowThreshold
                : _config.ShippingFeeAtOrAboveThreshold;
        }
    }
}
