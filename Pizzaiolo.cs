using System;

namespace ProjectA_OOP
{
    public class Pizzaiolo : Person
    {
        private int _experienceYears;

        public int ExperienceYears
        {
            get => _experienceYears;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Стаж роботи не може бути від'ємним!");
                _experienceYears = value;
            }
        }

        public override string Role => "Піцайоло (Шеф-кухар)";

        public Pizzaiolo(int id, string name, int experienceYears) : base(id, name)
        {
            ExperienceYears = experienceYears;
        }

        public void CookOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order), "Замовлення не може бути null!");

            order.ChangeStatus(OrderStatus.Cooking);
            order.ChangeStatus(OrderStatus.Ready);
        }

        public override string GetPersonInfo()
        {
            return $"[ID: {Id}] {Role}: {Name}, стаж: {ExperienceYears} р.";
        }

        public override string GetGreeting()
        {
            return $"Зміна розпочата! Кухар {Name} (стаж {ExperienceYears} р.) готовий випікати піцу.";
        }
    }
}
