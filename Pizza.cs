using System;

namespace ProjectA_OOP
{
    public class Pizza : IOrderable, IComparable<Pizza>, ICloneable
    {
        private string _title;
        private decimal _price;

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва піци не може бути порожньою!");
                _title = value;
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Ціна піци повинна бути більшою за 0!");
                _price = value;
            }
        }

        public PizzaSize Size { get; set; }

        public Pizza(string title, PizzaSize size, decimal price)
        {
            Title = title;
            Size = size;
            Price = price;
        }

        public string GetDescription()
        {
            return $"Піца \"{Title}\" ({Size}) — {Price} грн";
        }

        public int CompareTo(Pizza other)
        {
            if (other == null) return 1;
            return Price.CompareTo(other.Price);
        }

        public object Clone()
        {
            return new Pizza(Title, Size, Price);
        }
    }
}
