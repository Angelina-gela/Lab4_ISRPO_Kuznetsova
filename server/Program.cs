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

            Console.Write("\nВыберите пункт: ");
        string choice = Console.ReadLine();
        
        switch (choice)
        {
            case "1": Console.WriteLine("Кузнецова Ангелина"); break;
            case "2": Console.WriteLine("[Твоя группа]"); break;
            case "3": Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")); break;
            case "4": Console.WriteLine("Выход..."); break;
            default: Console.WriteLine("Неверный выбор"); break;
        }
    }
}