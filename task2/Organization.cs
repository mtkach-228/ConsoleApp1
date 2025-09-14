using System;

namespace PracticeWork1.Task2
{
    class Organization
    {
        // Закриті поля
        private string name;
        private string address;
        private int yearOfCreation;
        private string director;

        // Конструктор без параметрів
        public Organization()
        {
        }

        // Метод для зміни полів і виведення їх значень
        public void UpdateOrganization(string name, string address, int yearOfCreation, string director)
        {
            this.name = name;
            this.address = address;
            this.yearOfCreation = yearOfCreation;
            this.director = director;

            Console.WriteLine("\nОновлені дані про організацію:");
            Console.WriteLine($"Назва: {name}");
            Console.WriteLine($"Адреса: {address}");
            Console.WriteLine($"Рік створення: {yearOfCreation}");
            Console.WriteLine($"Керівник: {director}");
        }

        // Метод перевірки року створення
        public void CheckYear() => Console.WriteLine(yearOfCreation > 2010
            ? $"Це нова організація. Рік її створення: {yearOfCreation}"
            : $"Це вже не нова організація. Рік її створення: {yearOfCreation}");

        // Властивості для доступу до полів
        public string Name { get => name; set => name = value; }
        public string Address { get => address; set => address = value; }
        public int YearOfCreation { get => yearOfCreation; set => yearOfCreation = value; }
        public string Director { get => director; set => director = value; }
    }
}