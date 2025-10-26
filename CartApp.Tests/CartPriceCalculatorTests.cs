using CartApp;
using CartApp.Models;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
namespace CartApp.Tests
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void EmptyCart_ReturnsZero()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> listaVacia = new List<Item>();

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(listaVacia, null, false, false);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Carrito vacío: total = 0.", output);

            Assert.Pass();
        }
        [Test]
        public void SingleItem_100_NoCoupon_NoVip_Total142_00()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("Taza", 100m, false)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(items, null, false, false);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Q142.00", output);

            Assert.Pass();
        }

        [Test]
        public void SingleItem_250_NoCoupon_NoVip_Total280_00()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("Plato", 250m, false)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(items, null, false, false);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Q280.00", output);

            Assert.Pass();
        }

        [Test]
        public void TwoItems_80_60_WithPROMO10_Total171_12()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("A", 80m, false),
                new Item("B", 60m, false)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(items, "PROMO10", false, false);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Q171.12", output);

            Assert.Pass();

        }

        [Test]
        public void Fragile_210_WithPROMO10_Total226_68()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("Florero", 210m, true)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(items, "PROMO10", false, false);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Q226.68", output);

            Assert.Pass();
        }

        [Test]
        public void TwoFragile_90_120_NoCoupon_Total250_20()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("J1", 90m, true),
                new Item("J2", 120m, true)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(items, null, false, false);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Q250.20", output);

            Assert.Pass();
        }

        [Test]
        public void ShippingBoundary_199_99_vs_200_00()
        {
            //CASO A
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> casoA = new List<Item>
            {
                new Item("X", 199.99m, false)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(casoA, null, false, false);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Q253.99", output);

            //CASO B
            StringWriter sw2 = new StringWriter();
            TextWriter original2 = Console.Out;
            Console.SetOut(sw2);

            List<Item> casoB = new List<Item>
            {
                new Item("X", 200m, false)
            };

            var calculator2 = new CartPriceCalculator();
            decimal result2 = calculator2.CalculateTotal(casoB, null, false, false);

            Console.SetOut(original2);
            string output2 = sw2.ToString();

            StringAssert.Contains("Q224.00", output2);

            Assert.Pass();
        }

        [Test]
        public void NegativePrice_ThrowsArgumentException_WithItemName()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("Defectuoso", -5m, false)
            };

            var calculator = new CartPriceCalculator();

            var ex = Assert.Throws<ArgumentException>(() =>
            {
                calculator.CalculateTotal(items, null, false, false);
            });

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Defectuoso", ex.Message, output);

            Assert.Pass();

        }

        [Test]
        public void VipAndPROMO10_TwoItems_100_60_ExpectedTotals()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("A", 100m, false),
                new Item("B", 60m, false)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(items, "PROMO10", true, false);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Q182.32", output);

            Assert.Pass();
        }

        [Test]
        public void InvalidCoupon_IgnoresDiscount_TotalUnchanged()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("X", 100m, false)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(items, "PROMO5", false, false);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Q142.00", output);

            Assert.Pass();
        }
        [Test]
        public void Receipt_Prints_Keywords_ToConsole()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("X", 100m, false)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(items, null, false, false);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("RECIBO", output);
            StringAssert.Contains("Subtotal", output);
            StringAssert.Contains("TOTAL", output);
            StringAssert.Contains("X", output);
            Assert.Pass();
        }
        [Test]
        public void EmailReceipt_FlagTrue_PrintsEmailBlock()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("X", 100m, false)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(items, null, false, true);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Enviando Email", output);
            Assert.Pass();

        }
        [Test]
        public void Combined_Fragile_Promo10_VIP_Email_Total224_44()
        {
            StringWriter sw = new StringWriter();
            TextWriter original = Console.Out;
            Console.SetOut(sw);


            List<Item> items = new List<Item>
            {
                new Item("A", 120m, true),
                new Item("B", 100m, false)
            };

            var calculator = new CartPriceCalculator();
            decimal result = calculator.CalculateTotal(items, "PROMO10", true, true);

            Console.SetOut(original);
            string output = sw.ToString();

            StringAssert.Contains("Q224.44", output);
            StringAssert.Contains("RECIBO", output);
            StringAssert.Contains("Enviando Email", output);
            Assert.Pass();
        }
    }
}
