using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjectA_OOP;
using System;

namespace ProjectA_OOP.Tests
{
    [TestClass]
    public class CustomerTests
    {
        [TestMethod]
        public void Constructor_ValidData_ShouldCreateCustomerWithZeroBonuses()
        {
            Customer customer = new Customer(1, "Олександр", "+380991112233");

            Assert.AreEqual(1, customer.Id);
            Assert.AreEqual("Олександр", customer.Name);
            Assert.AreEqual("+380991112233", customer.Phone);
            Assert.AreEqual(0, customer.BonusPoints);
        }

        [TestMethod]
        public void Name_SetEmptyString_ShouldThrowArgumentException()
        {
            Customer customer = new Customer(1, "Олександр", "+380991112233");

            try
            {
                customer.Name = "";
                Assert.Fail("помилка: ім'я клієнта не може бути порожнім");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void Phone_SetEmptyString_ShouldThrowArgumentException()
        {
            Customer customer = new Customer(1, "Іван", "+380501234567");

            try
            {
                customer.Phone = "";
                Assert.Fail("помилка: телефон клієнта не може бути порожнім");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void Phone_SetValidNewPhone_ShouldUpdatePhone()
        {
            Customer customer = new Customer(1, "Іван", "+380501234567");
            customer.Phone = "+380977778899";

            Assert.AreEqual("+380977778899", customer.Phone);
        }

        [TestMethod]
        public void AddBonusPoints_PositiveOrderAmount_ShouldIncreaseBonusPoints()
        {
            Customer customer = new Customer(1, "Олена", "+380671112233");
            customer.AddBonusPoints(500m);

            Assert.IsTrue(customer.BonusPoints > 0);
        }

        [TestMethod]
        public void AddBonusPoints_NegativeAmount_ShouldThrowArgumentException()
        {
            Customer customer = new Customer(1, "Олена", "+380671112233");

            try
            {
                customer.AddBonusPoints(-100m);
                Assert.Fail("помилка: не можна нарахувати бонуси за від'ємну суму");
            }
            catch (ArgumentException) { }
        }
    }
}
