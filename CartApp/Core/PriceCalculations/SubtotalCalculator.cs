using System.Collections.Generic;
using System.Linq;
using CartApp.Core.Calcs.Interfaces;
using CartApp.Models;

namespace CartApp.Core.Calcs
{
    public class SubtotalCalculator : ISubtotalCalculator
    {
        public decimal Calculate(List<Item> cartItems)
        {
            return cartItems.Sum(it => it.Price);
        }
    }
}
