using System;

namespace _2._05._2026
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Демонстрация наследования  ===\n");

            
            Console.WriteLine("---  Люди, Студент, Преподаватель ---");
            People person = new People("Иван Петров", 45);
            Student student = new Student("Анна Сидорова", 20, 3, 101);
            Teacher teacher = new Teacher("Сергей Иванович", 52, 25, 2);

            Console.WriteLine(person.GetInfo());
            Console.WriteLine(student.GetInfo());
            Console.WriteLine(teacher.GetInfo());
            Console.WriteLine($"Зарплата преподавателя: {teacher.CalculateSalary():F2} руб.\n");

            
            Console.WriteLine("---  Общественный транспорт, Автобулс, Троллейбус ---");
            Bus bus = new Bus("410", 60, 70, 200);
            Trolleybus trolley = new Trolleybus("Т456ТР", 80, 55, 300);

            Console.WriteLine(bus.GetInfo());
            Console.WriteLine($"Максимальное расстояние автобуса: {bus.CalculateMaxDistance():F2} км");
            Console.WriteLine(trolley.GetInfo());
            Console.WriteLine($"Максимальное расстояние троллейбуса: {trolley.CalculateMaxDistance():F2} км");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}