using System;

namespace ProjectA_OOP
{
    public class Drink : IOrderable
    {
        private string _title;
        private decimal _price;

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва напою не може бути порожньою!");
                _title = value;
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Ціна напою повинна бути більшою за 0!");
                _price = value;
            }
        }

        public int VolumeMl { get; set; }

        public Drink(string title, int volumeMl, decimal price)
        {
            Title = title;
            VolumeMl = volumeMl;
            Price = price;
        }

        public string GetDescription()
        {
            return $"Напій \"{Title}\" ({VolumeMl} мл) — {Price} грн";
        }
    }
}
