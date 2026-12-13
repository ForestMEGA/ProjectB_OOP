using System;
using System.Collections.Generic;

namespace ProjectA_OOP
{
    public class Order
    {
        private List<IOrderable> _items;
        
        public int OrderId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public OrderStatus Status { get; private set; }
        public Customer Client { get; private set; }
        public Pizzaiolo Chef { get; private set; }
        public List<IOrderable> Items => _items;

        public Order(int orderId, Customer client, Pizzaiolo chef)
        {
            OrderId = orderId;
            Client = client ?? throw new ArgumentNullException(nameof(client));
            Chef = chef ?? throw new ArgumentNullException(nameof(chef));
            CreatedAt = DateTime.Now;
            Status = OrderStatus.New;
            _items = new List<IOrderable>();
        }

        public void AddItem(IOrderable item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Не можна додати порожній товар!");
            _items.Add(item);
        }

        public bool RemoveItem(IOrderable item)
        {
            return _items.Remove(item);
        }

        public decimal CalculateTotalPrice()
        {
            decimal total = 0m;
            for (int i = 0; i < _items.Count; i++)
            {
                total += _items[i].Price;
            }
            return total;
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            if (Status == OrderStatus.Cancelled)
                throw new InvalidOperationException("Скасоване замовлення не можна змінювати!");
            Status = newStatus;
        }
    }
}
