using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjectA_OOP;
using System;

namespace ProjectA_OOP.Tests
{
    [TestClass]
    public class PizzaioloTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldSetAllProperties()
        {
            Pizzaiolo chef = new Pizzaiolo(1, "Маріо", 5);

            Assert.AreEqual(1, chef.Id);
            Assert.AreEqual("Маріо", chef.Name);
            Assert.AreEqual(5, chef.ExperienceYears);
        }

        [TestMethod]
        public void Name_SetEmpty_ShouldThrowArgumentException()
        {
            Pizzaiolo chef = new Pizzaiolo(1, "Маріо", 5);

            try
            {
                chef.Name = " ";
                Assert.Fail("помилка: ім'я кухаря не може бути порожнім");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void ExperienceYears_NegativeValue_ShouldThrowArgumentException()
        {
            Pizzaiolo chef = new Pizzaiolo(1, "Маріо", 5);

            try
            {
                chef.ExperienceYears = -2;
                Assert.Fail("помилка: стаж роботи не може бути від'ємним");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void CookOrder_ValidOrder_ShouldChangeOrderStatusToReady()
        {
            Customer client = new Customer(1, "Максим", "+380931112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Луїджі", 4);
            Order order = new Order(10, client, chef);

            chef.CookOrder(order);

            Assert.AreEqual(OrderStatus.Ready, order.Status);
        }

        [TestMethod]
        public void CookOrder_NullOrder_ShouldThrowArgumentNullException()
        {
            Pizzaiolo chef = new Pizzaiolo(1, "Луїджі", 4);

            try
            {
                chef.CookOrder(null);
                Assert.Fail("помилка: кухар не може готувати неіснуюче замовлення (null)");
            }
            catch (ArgumentNullException) { }
        }
    }
}
