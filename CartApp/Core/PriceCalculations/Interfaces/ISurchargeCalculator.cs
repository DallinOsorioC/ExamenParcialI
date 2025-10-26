using System.Collections.Generic;
using CartApp.Models;

namespace CartApp.Core.Calcs.Interfaces
{
    public interface ISurchargeCalculator
    {
        decimal Calculate(List<Item> cartItems);
    }
}
