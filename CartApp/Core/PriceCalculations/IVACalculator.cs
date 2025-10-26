using System;
using CartApp.Core.Calcs.Interfaces;
using CartApp.Settings.interfaces;

namespace CartApp.Core.Calcs
{
    public class IVACalculator : IIVACalculator
    {
        private readonly IConfigsDTO _config;

        public IVACalculator(IConfigsDTO config)
        {
            _config = config;
        }

        public decimal Calculate(decimal subtotalAfterDiscount)
        {
            return Math.Round(subtotalAfterDiscount * _config.TaxRate, 2, MidpointRounding.AwayFromZero);
        }
    }
}
