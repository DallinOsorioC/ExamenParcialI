using System;
using System.Collections.Generic;
using CartApp.Core.Calcs.Interfaces;
using CartApp.Models;

namespace CartApp.Core.Calcs
{
    public class CartValidator : ICartValidator
    {
        public void Validate(List<Item> cartItems)
        {
            if (cartItems == null || cartItems.Count == 0)
                return;

            foreach (var cartItem in cartItems)
            {
                if (cartItem.Price < 0)
                    throw new ArgumentException($"Precio Negativo para: {cartItem.Name}");
            }
        }
    }
}
