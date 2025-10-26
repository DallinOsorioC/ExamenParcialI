using System.Collections.Generic;
using CartApp.Models;

namespace CartApp.Core.Calcs.Interfaces
{
    public interface ICartValidator
    {
        void Validate(List<Item> cartItems);
    }
}
