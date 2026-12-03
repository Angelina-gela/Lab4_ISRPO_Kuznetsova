using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Добро пожаловать!");
        Console.WriteLine("ФИО: Кузнецова Ангелина");
        Console.WriteLine("Группа: [ИСП-242]");
        Console.WriteLine($"Текущая дата и время: {DateTime.Now}");
        Console.WriteLine("\nМеню:");
        Console.WriteLine("1 — Показать ФИО");
        Console.WriteLine("2 — Показать группу");
        Console.WriteLine("3 — Показать дату");
        Console.WriteLine("4 — Выход");
    }
}