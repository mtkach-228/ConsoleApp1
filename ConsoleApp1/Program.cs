class Program
{
    static void Main(string[] args)
    {
        // створення та ініціалізація об’єкта
        Student stud = new("Вася", 19, 2, 60);

        // визначення ролі
        string role = stud.GetRole(stud.Course);
        Console.WriteLine($"Цей студент {role}");

        // вивід повідомлення за рейтингом
        stud.StudentRating();

        // редагування даних
        stud.EditStudent("Петро", 20, 90);

        // виведення оновленої інформації
        Console.WriteLine("\nОновлені дані про студента:");
        Console.WriteLine($"Ім'я: {stud.Name}");
        Console.WriteLine($"Вік: {stud.Age}");
        Console.WriteLine($"Курс: {stud.Course}");
        Console.WriteLine($"Рейтинг: {stud.Rating}");
    }
}
