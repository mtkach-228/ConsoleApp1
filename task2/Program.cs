using System;

namespace PracticeWork1.Task2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Налаштування кодування для коректного відображення кирилиці
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Створення об'єкта
            Organization org = new Organization();

            // Ініціалізація полів через властивості
            org.Name = "ТехноКорп";
            org.Address = "вул. Центральна, 10";
            org.YearOfCreation = 2015;
            org.Director = "Іван Іванов";

            // Виведення початкових даних
            Console.WriteLine("Початкові дані про організацію:");
            Console.WriteLine($"Назва: {org.Name}");
            Console.WriteLine($"Адреса: {org.Address}");
            Console.WriteLine($"Рік створення: {org.YearOfCreation}");
            Console.WriteLine($"Керівник: {org.Director}");

            // Перевірка року створення
            org.CheckYear();

            // Оновлення даних
            org.UpdateOrganization("НоваКомпанія", "вул. Нова, 5", 2005, "Петро Петров");

            // Повторна перевірка року створення
            org.CheckYear();

            // Затримка для перегляду результатів
            Console.ReadLine();
        }
    }
}