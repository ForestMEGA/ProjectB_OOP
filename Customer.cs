using System;

namespace ProjectA_OOP
{
    public class Customer : Person
    {
        private string _phone;

        public string Phone
        {
            get => _phone;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Телефон не може бути порожнім!");
                _phone = value;
            }
        }

        public int BonusPoints { get; private set; }

        public override string Role => "Клієнт піцерії";

        public Customer(int id, string name, string phone) : base(id, name)
        {
            Phone = phone;
            BonusPoints = 0;
        }

        public void AddBonusPoints(decimal orderAmount)
        {
            if (orderAmount < 0)
                throw new ArgumentException("Сума замовлення не може бути від'ємною!");
            BonusPoints += (int)(orderAmount * 0.1m);
        }

        public override string GetPersonInfo()
        {
            return $"[ID: {Id}] {Role}: {Name}, тел: {Phone}, бонуси: {BonusPoints}";
        }

        public override string GetGreeting()
        {
            return $"Раді знову бачити вас у нашій піцерії, {Name}! Ваші бонуси: {BonusPoints}.";
        }
    }
}
