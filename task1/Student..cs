using System;

// Исправлено: заменено пространство имён с файловой области на обычный синтаксис
namespace PracticeWork1.Task1
{
    class Student
    {
        // Закриті поля
        private string name;
        private int age;
        private int course;
        private double rating;

        // Конструктор із параметрами
        public Student(string name, int age, int course, double rating)
        {
            this.name = name;
            this.age = age;
            this.course = course;
            this.rating = rating;
        }

        // Метод редагування даних студента
        public void EditStudent(string name, int age, double rating)
        {
            this.name = name;
            this.age = age;
            this.rating = rating;
        }

        // Метод визначення ролі залежно від курсу
        public string GetRole(int course) => course <= 4 ? "бакалавр" : "магістр";

        // Метод виведення повідомлення залежно від рейтингу
        public void StudentRating()
        {
            if (rating >= 82)
                Console.WriteLine("Привіт відмінникам");
            else if (rating <= 60)
                Console.WriteLine("Перездача! Треба краще вчитися!");
            else
                Console.WriteLine("Можна вчитися ще краще!");
        }

        // Властивості для доступу до полів
        public string Name { get => name; set => name = value; }
        public int Age { get => age; set => age = value; }
        public int Course { get => course; set => course = value; }
        public double Rating { get => rating; set => rating = value; }
    }
}