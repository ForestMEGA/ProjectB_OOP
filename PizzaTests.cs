using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjectA_OOP;
using System;

namespace ProjectA_OOP.Tests
{
    [TestClass]
    public class PizzaTests
    {
        [TestMethod]
        public void Constructor_ValidParameters_ShouldSetPropertiesCorrectly()
        {
            Pizza pizza = new Pizza("Маргарита", PizzaSize.Medium, 220m);

            Assert.AreEqual("Маргарита", pizza.Title);
            Assert.AreEqual(PizzaSize.Medium, pizza.Size);
            Assert.AreEqual(220m, pizza.Price);
        }

        [TestMethod]
        public void Constructor_InvalidPrice_ShouldThrowArgumentException()
        {
            try
            {
                Pizza pizza = new Pizza("Маргарита", PizzaSize.Small, -100m);
                Assert.Fail("помилка: конструктор мав заблокувати від'ємну ціну");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void Title_SetValidValue_ShouldUpdateTitle()
        {
            Pizza pizza = new Pizza("Маргарита", PizzaSize.Medium, 220m);
            pizza.Title = "Карбонара";

            Assert.AreEqual("Карбонара", pizza.Title);
        }

        [TestMethod]
        public void Title_SetEmptyOrWhitespace_ShouldThrowArgumentException()
        {
            Pizza pizza = new Pizza("Пепероні", PizzaSize.Large, 300m);

            try
            {
                pizza.Title = "   ";
                Assert.Fail("помилка: назва піци не може бути порожньою");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void Price_SetZeroOrNegativeValue_ShouldThrowArgumentException()
        {
            Pizza pizza = new Pizza("Пепероні", PizzaSize.Large, 300m);

            try
            {
                pizza.Price = 0m;
                Assert.Fail("помилка: ціна не може дорівнювати нулю або бути меншою");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void Size_ChangePizzaSize_ShouldUpdateSizeProperty()
        {
            Pizza pizza = new Pizza("Гавайська", PizzaSize.Small, 190m);
            pizza.Size = PizzaSize.Large;

            Assert.AreEqual(PizzaSize.Large, pizza.Size);
        }

        [TestMethod]
        public void GetDescription_ValidPizza_ShouldReturnFormattedStringWithDetails()
        {
            Pizza pizza = new Pizza("Чотири сири", PizzaSize.Large, 350m);
            string desc = pizza.GetDescription();

            Assert.IsTrue(desc.Contains("Чотири сири"));
            Assert.IsTrue(desc.Contains("Large"));
            Assert.IsTrue(desc.Contains("350"));
        }
    }
}
