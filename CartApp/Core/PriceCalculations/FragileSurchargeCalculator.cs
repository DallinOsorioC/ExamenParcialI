using System.Collections.Generic;
using System.Linq;
using CartApp.Core.Calcs.Interfaces;
using CartApp.Models;
using CartApp.Settings.interfaces;

namespace CartApp.Core.Calcs
{
    public class FragileSurchargeCalculator : ISurchargeCalculator
    {
        private readonly IConfigsDTO _config;

        public FragileSurchargeCalculator(IConfigsDTO config)
        {
            _config = config;
        }

        public decimal Calculate(List<Item> cartItems)
        {
            bool hasFragileItems = cartItems.Any(it => it.IsFragile);
            return hasFragileItems ? _config.FragileItemFee : 0m;
        }
    }
}
