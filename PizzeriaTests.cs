#pragma warning disable MSTEST0037 // вимикаю зайві підказки аналізатора MSTest

using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjectA_OOP;
using System;

namespace ProjectA_OOP.Tests
{
    [TestClass]
    public class PizzeriaTests
    {
        [TestMethod]
        public void Constructor_ValidNameAndAddress_ShouldInitializeEmptyLists()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");

            Assert.AreEqual("Bella Napoli", pizzeria.Name);
            Assert.AreEqual("вул. Хрещатик, 10", pizzeria.Address);
            Assert.IsEmpty(pizzeria.Menu);
            Assert.IsEmpty(pizzeria.Orders);
        }

        [TestMethod]
        public void AddPizzaToMenu_NewPizza_ShouldIncreaseMenuCount()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Pizza pizza = new Pizza("Діабло", PizzaSize.Medium, 260m);

            pizzeria.AddPizzaToMenu(pizza);

            Assert.HasCount(1, pizzeria.Menu);
        }

        [TestMethod]
        public void RemovePizzaFromMenu_ExistingPizza_ShouldReturnTrueAndRemove()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Pizza pizza = new Pizza("Діабло", PizzaSize.Medium, 260m);

            pizzeria.AddPizzaToMenu(pizza);
            bool removed = pizzeria.RemovePizzaFromMenu(pizza);

            Assert.IsTrue(removed);
            Assert.IsEmpty(pizzeria.Menu);
        }

        [TestMethod]
        public void RegisterCustomer_ValidCustomer_ShouldAddToCustomersList()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Customer client = new Customer(1, "Анна", "+380631112233");

            pizzeria.RegisterCustomer(client);

            Assert.HasCount(1, pizzeria.Customers);
            Assert.AreEqual("Анна", pizzeria.Customers[0].Name);
        }

        [TestMethod]
        public void FindCustomerByPhone_ExistingPhone_ShouldReturnCustomer()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Customer client = new Customer(1, "Анна", "+380631112233");
            pizzeria.RegisterCustomer(client);

            Customer? found = pizzeria.FindCustomerByPhone("+380631112233");

            Assert.IsNotNull(found);
            Assert.AreEqual("Анна", found.Name);
        }

        [TestMethod]
        public void FindCustomerByPhone_NonExistingPhone_ShouldReturnNull()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Customer? found = pizzeria.FindCustomerByPhone("+380000000000");

            Assert.IsNull(found);
        }

        [TestMethod]
        public void HirePizzaiolo_ValidChef_ShouldAddToStaffList()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Pizzaiolo chef = new Pizzaiolo(1, "Джузеппе", 8);

            pizzeria.HirePizzaiolo(chef);

            Assert.HasCount(1, pizzeria.Staff);
        }

        [TestMethod]
        public void CancelOrder_ExistingOrderId_ShouldChangeStatusToCancelled()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Customer client = new Customer(1, "Іван", "+380501234567");
            Pizzaiolo chef = new Pizzaiolo(1, "Антоніо", 7);

            Order order = pizzeria.CreateOrder(client, chef);
            pizzeria.CancelOrder(order.OrderId);

            Assert.AreEqual(OrderStatus.Cancelled, order.Status);
        }

        [TestMethod]
        public void GetTotalRevenue_DeliveredAndCancelledOrders_ShouldCalculateOnlyDeliveredSum()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Customer client = new Customer(1, "Іван", "+380501234567");
            Pizzaiolo chef = new Pizzaiolo(1, "Антоніо", 7);

            Order order1 = pizzeria.CreateOrder(client, chef);
            order1.AddItem(new Pizza("Маргарита", PizzaSize.Medium, 200m));
            order1.ChangeStatus(OrderStatus.Delivered);

            Order order2 = pizzeria.CreateOrder(client, chef);
            order2.AddItem(new Pizza("Пепероні", PizzaSize.Large, 300m));
            order2.ChangeStatus(OrderStatus.Cancelled);

            decimal revenue = pizzeria.GetTotalRevenue();

            Assert.AreEqual(200m, revenue);
        }
    }
}
