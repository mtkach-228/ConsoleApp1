using System;

// Исправлено: заменено пространство имён с файловой области на обычный синтаксис
namespace PracticeWork1.Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Налаштування кодування для коректного відображення кирилиці
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Створення та ініціалізація об'єкта
            Student stud = new Student("Вася", 19, 2, 60);

            // Отримання ролі
            string stRole = stud.GetRole(2);
            Console.WriteLine($"Цей студент: {stRole}");

            // Виведення повідомлення залежно від рейтингу
            stud.StudentRating();

            // Редагування даних студента
            stud.EditStudent("Петро", 20, 90);

            // Виведення оновлених даних
            Console.WriteLine("\nОновлені дані про студента:");
            Console.WriteLine($"Ім'я: {stud.Name}");
            Console.WriteLine($"Вік: {stud.Age}");
            Console.WriteLine($"Курс: {stud.Course}");
            Console.WriteLine($"Рейтинг: {stud.Rating}");

            // Затримка для перегляду результатів
            Console.ReadLine();
        }
    }
}