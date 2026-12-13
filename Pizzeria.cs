using System;
using System.Collections.Generic;

namespace ProjectA_OOP
{
    public class Pizzeria
    {
        private List<Pizza> _menu;
        private List<Customer> _customers;
        private List<Pizzaiolo> _staff;
        private List<Order> _orders;
        private int _nextOrderId = 1;

        public string Name { get; set; }
        public string Address { get; set; }
        public List<Pizza> Menu => _menu;
        public List<Customer> Customers => _customers;
        public List<Pizzaiolo> Staff => _staff;
        public List<Order> Orders => _orders;

        public Pizzeria(string name, string address)
        {
            Name = name;
            Address = address;
            _menu = new List<Pizza>();
            _customers = new List<Customer>();
            _staff = new List<Pizzaiolo>();
            _orders = new List<Order>();
        }

        public void AddPizzaToMenu(Pizza pizza)
        {
            if (pizza == null) throw new ArgumentNullException(nameof(pizza));
            _menu.Add(pizza);
        }

        public bool RemovePizzaFromMenu(Pizza pizza)
        {
            return _menu.Remove(pizza);
        }

        public void RegisterCustomer(Customer customer)
        {
            if (customer == null) throw new ArgumentNullException(nameof(customer));
            _customers.Add(customer);
        }

        public Customer FindCustomerByPhone(string phone)
        {
            for (int i = 0; i < _customers.Count; i++)
            {
                if (_customers[i].Phone == phone)
                    return _customers[i];
            }
            return null;
        }

        public void HirePizzaiolo(Pizzaiolo chef)
        {
            if (chef == null) throw new ArgumentNullException(nameof(chef));
            _staff.Add(chef);
        }

        public Order CreateOrder(Customer customer, Pizzaiolo chef)
        {
            Order order = new Order(_nextOrderId++, customer, chef);
            _orders.Add(order);
            return order;
        }

        public void CancelOrder(int orderId)
        {
            for (int i = 0; i < _orders.Count; i++)
            {
                if (_orders[i].OrderId == orderId)
                {
                    _orders[i].ChangeStatus(OrderStatus.Cancelled);
                    return;
                }
            }
            throw new ArgumentException($"Замовлення з ID {orderId} не знайдено!");
        }

        public decimal GetTotalRevenue()
        {
            decimal revenue = 0m;
            for (int i = 0; i < _orders.Count; i++)
            {
                if (_orders[i].Status == OrderStatus.Delivered)
                {
                    revenue += _orders[i].CalculateTotalPrice();
                }
            }
            return revenue;
        }
    }
}
