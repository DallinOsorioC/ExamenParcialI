using System.Collections.Generic;
using CartApp.Models;

namespace CartApp.Core.Calcs.Interfaces
{
    public interface ISubtotalCalculator
    {
        decimal Calculate(List<Item> cartItems);
    }
}
