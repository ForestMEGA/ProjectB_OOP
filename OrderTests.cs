using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjectA_OOP;
using System;

namespace ProjectA_OOP.Tests
{
    [TestClass]
    public class OrderTests
    {
        [TestMethod]
        public void Constructor_ValidParameters_ShouldCreateNewEmptyOrder()
        {
            Customer client = new Customer(1, "Олександр", "+380991112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Маріо", 5);
            Order order = new Order(101, client, chef);

            Assert.AreEqual(101, order.OrderId);
            Assert.AreEqual(OrderStatus.New, order.Status);
            Assert.AreEqual(0, order.Items.Count);
        }

        [TestMethod]
        public void AddItem_ValidPizza_ShouldIncreaseItemsCount()
        {
            Customer client = new Customer(1, "Олександр", "+380991112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Маріо", 5);
            Order order = new Order(101, client, chef);

            order.AddItem(new Pizza("Маргарита", PizzaSize.Small, 180m));

            Assert.HasCount(1, order.Items);
        }

        [TestMethod]
        public void AddItem_NullItem_ShouldThrowArgumentNullException()
        {
            Customer client = new Customer(1, "Олександр", "+380991112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Маріо", 5);
            Order order = new Order(101, client, chef);

            try
            {
                order.AddItem(null);
                Assert.Fail("помилка: не можна додати пустий товар (null) у замовлення");
            }
            catch (ArgumentNullException) { }
        }

        [TestMethod]
        public void RemoveItem_ExistingPizza_ShouldReturnTrueAndDecreaseCount()
        {
            Customer client = new Customer(1, "Олександр", "+380991112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Маріо", 5);
            Order order = new Order(101, client, chef);
            Pizza pizza = new Pizza("Маргарита", PizzaSize.Small, 180m);

            order.AddItem(pizza);
            bool removed = order.RemoveItem(pizza);

            Assert.IsTrue(removed);
            Assert.AreEqual(0, order.Items.Count);
        }

        [TestMethod]
        public void CalculateTotalPrice_MultiplePizzas_ShouldReturnCorrectSum()
        {
            Customer client = new Customer(1, "Олександр", "+380991112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Маріо", 5);
            Order order = new Order(101, client, chef);

            order.AddItem(new Pizza("Маргарита", PizzaSize.Small, 180m));
            order.AddItem(new Pizza("Гавайська", PizzaSize.Large, 270m));

            Assert.AreEqual(450m, order.CalculateTotalPrice());
        }

        [TestMethod]
        public void CalculateTotalPrice_EmptyOrder_ShouldReturnZero()
        {
            Customer client = new Customer(1, "Олена", "+380671112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Луїджі", 3);
            Order order = new Order(102, client, chef);

            Assert.AreEqual(0m, order.CalculateTotalPrice());
        }

        [TestMethod]
        public void ChangeStatus_ValidSequence_ShouldUpdateOrderStatus()
        {
            Customer client = new Customer(1, "Олена", "+380671112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Луїджі", 3);
            Order order = new Order(102, client, chef);

            order.ChangeStatus(OrderStatus.Cooking);
            Assert.AreEqual(OrderStatus.Cooking, order.Status);

            order.ChangeStatus(OrderStatus.Delivered);
            Assert.AreEqual(OrderStatus.Delivered, order.Status);
        }

        [TestMethod]
        public void ChangeStatus_ModifyCancelledOrder_ShouldThrowInvalidOperationException()
        {
            Customer client = new Customer(1, "Іван", "+380501234567");
            Pizzaiolo chef = new Pizzaiolo(1, "Антоніо", 7);
            Order order = new Order(103, client, chef);

            order.ChangeStatus(OrderStatus.Cancelled);

            try
            {
                order.ChangeStatus(OrderStatus.Cooking);
                Assert.Fail("помилка: скасоване замовлення не можна повернути в роботу");
            }
            catch (InvalidOperationException) { }
        }
    }
}
