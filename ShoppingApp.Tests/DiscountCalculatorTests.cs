
using Xunit;
using ShoppingApp;
using System;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator calculator = new DiscountCalculator();

        [Fact]
        public void StandardDiscount()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 10);

            Assert.Equal(900, result);
        }

        [Fact]
        public void ZeroDiscount()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 0);

            Assert.Equal(1000, result);
        }

        [Fact]
        public void InvalidDiscountException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000, 120));
        }

        [Fact]
        public void NegativePriceException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(-1000, 10));
        }
    }
}
