using System;

namespace ProjectA_OOP
{
    public abstract class Person
    {
        private string _name;

        public int Id { get; protected set; }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я не може бути порожнім!");
                _name = value;
            }
        }

        // абстрактна властивість
        public abstract string Role { get; }

        protected Person(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // абстрактний метод
        public abstract string GetPersonInfo();

        // віртуальний метод для демонстрації поліморфізму
        public virtual string GetGreeting()
        {
            return $"Вітаємо, {Name} ({Role})!";
        }
    }
}
