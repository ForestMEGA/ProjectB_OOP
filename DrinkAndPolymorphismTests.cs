#pragma warning disable MSTEST0037

using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjectA_OOP;
using System;
using System.Collections.Generic;

namespace ProjectA_OOP.Tests
{
    [TestClass]
    public class DrinkAndPolymorphismTests
    {
        [TestMethod]
        public void Drink_ConstructorAndDescription_ShouldWorkCorrectly()
        {
            Drink drink = new Drink("Coca-Cola", 500, 45m);

            Assert.AreEqual("Coca-Cola", drink.Title);
            Assert.AreEqual(500, drink.VolumeMl);
            Assert.AreEqual(45m, drink.Price);

            string desc = drink.GetDescription();
            Assert.IsTrue(desc.Contains("Coca-Cola"));
            Assert.IsTrue(desc.Contains("500"));
        }

        [TestMethod]
        public void Drink_InvalidTitleOrPrice_ShouldThrowArgumentException()
        {
            Drink drink = new Drink("Fanta", 330, 40m);

            try { drink.Title = ""; Assert.Fail(); } catch (ArgumentException) { }
            try { drink.Price = -10m; Assert.Fail(); } catch (ArgumentException) { }
        }

        [TestMethod]
        public void Person_MethodsAndRoles_ShouldReturnCorrectStrings()
        {
            Customer client = new Customer(1, "Олександр", "+380991112233");
            Pizzaiolo chef = new Pizzaiolo(2, "Маріо", 5);

            Assert.AreEqual("Клієнт піцерії", client.Role);
            Assert.AreEqual("Піцайоло (Шеф-кухар)", chef.Role);

            Assert.IsTrue(client.GetPersonInfo().Contains("Олександр"));
            Assert.IsTrue(chef.GetPersonInfo().Contains("Маріо"));

            Assert.IsTrue(client.GetGreeting().Contains("Олександр"));
            Assert.IsTrue(chef.GetGreeting().Contains("Маріо"));
        }

        [TestMethod]
        public void Pizza_CloneAndCompareTo_ShouldWorkCorrectly()
        {
            Pizza cheapPizza = new Pizza("Маргарита", PizzaSize.Small, 180m);
            Pizza expensivePizza = new Pizza("Чотири сири", PizzaSize.Large, 350m);

            Pizza cloned = (Pizza)cheapPizza.Clone();
            Assert.AreEqual(cheapPizza.Title, cloned.Title);
            Assert.AreEqual(cheapPizza.Price, cloned.Price);
            Assert.AreNotSame(cheapPizza, cloned);

            Assert.IsTrue(cheapPizza.CompareTo(expensivePizza) < 0);
            Assert.IsTrue(expensivePizza.CompareTo(cheapPizza) > 0);
            Assert.AreEqual(1, cheapPizza.CompareTo(null));
        }

        [TestMethod]
        public void Order_NullArgumentsInConstructor_ShouldThrowArgumentNullException()
        {
            Customer client = new Customer(1, "Іван", "+380501112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Луїджі", 3);

            try { Order o1 = new Order(1, null!, chef); Assert.Fail(); } catch (ArgumentNullException) { }
            try { Order o2 = new Order(1, client, null!); Assert.Fail(); } catch (ArgumentNullException) { }
        }

        [TestMethod]
        public void Pizzeria_InvalidOperations_ShouldThrowExceptions()
        {
            Pizzeria pizzeria = new Pizzeria("Test", "Address");

            try { pizzeria.AddPizzaToMenu(null!); Assert.Fail(); } catch (ArgumentNullException) { }
            try { pizzeria.RegisterCustomer(null!); Assert.Fail(); } catch (ArgumentNullException) { }
            try { pizzeria.HirePizzaiolo(null!); Assert.Fail(); } catch (ArgumentNullException) { }
            try { pizzeria.CancelOrder(999); Assert.Fail(); } catch (ArgumentException) { }
        }
    }
}
