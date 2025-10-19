using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MyLibrary;

namespace Lab21_22_App
{
    class Program
    {
        static string filePath = "Sluzhbovtsi.txt";

        static void Main()
        {Ц
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.ForegroundColor = ConsoleColor.Cyan;

            int choice;
            do
            {
                Console.Clear();
                Console.WriteLine("Лабораторна робота №21–22 — Дейко");
                Console.WriteLine("=== МЕНЮ ===");
                Console.WriteLine("1. Додати нового службовця");
                Console.WriteLine("2. Переглянути вміст файлу");
                Console.WriteLine("3. Вивести звіт");
                Console.WriteLine("4. Пошук службовця");
                Console.WriteLine("5. Вихід");
                Console.Write("Виберіть дію: ");
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Некоректний вибір!");
                    continue;
                }

                switch (choice)
                {
                    case 1: AddSluzhbovets(); break;
                    case 2: ShowFile(); break;
                    case 3: ShowReport(); break;
                    case 4: SearchSluzhbovets(); break;
                    case 5: Console.WriteLine("Вихід із програми..."); break;
                    default: Console.WriteLine("Невірний пункт!"); break;
                }

                if (choice != 5)
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                    Console.ReadKey();
                }

            } while (choice != 5);
        }

        static void AddSluzhbovets()
        {
            Console.Clear();
            Console.WriteLine("=== Додавання нового службовця ===");
            try
            {
                Console.Write("Ідентифікаційний номер: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Прізвище: ");
                string prizvyshche = Console.ReadLine();

                Console.Write("Підрозділ: ");
                string pidrozdil = Console.ReadLine();

                Console.Write("Посада: ");
                string posada = Console.ReadLine();

                Console.Write("Оклад: ");
                double oklad = double.Parse(Console.ReadLine());

                Sluzhbovets s = new Sluzhbovets(id, prizvyshche, pidrozdil, posada, oklad);

                using (StreamWriter sw = new StreamWriter(filePath, true))
                {
                    sw.WriteLine(s.ToString());
                }

                Console.WriteLine("✅ Службовця додано у файл!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }

        static void ShowFile()
        {
            Console.Clear();
            Console.WriteLine("=== Вміст файлу ===");
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл ще не створено!");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
                Console.WriteLine(line);
        }

        static void ShowReport()
        {
            Console.Clear();
            Console.WriteLine("=== Звіт про службовців ===");
            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл не знайдено!");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            int count = 0;
            double totalOklad = 0;

            foreach (string line in lines)
            {
                string[] data = line.Split(' ');
                if (data.Length >= 5)
                {
                    count++;
                    totalOklad += double.Parse(data[4]);
                    Console.WriteLine($"{count}. {data[1]} ({data[2]}, {data[3]}) — {data[4]} грн");
                }
            }

            Console.WriteLine($"\nЗагальна кількість службовців: {count}");
            Console.WriteLine($"Сума окладів: {totalOklad} грн");
        }

        static void SearchSluzhbovets()
        {
            Console.Clear();
            Console.WriteLine("=== Пошук службовця ===");

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Файл відсутній!");
                return;
            }

            Console.Write("Введіть прізвище для пошуку: ");
            string prizvyshche = Console.ReadLine().ToLower();

            Console.Write("Введіть мінімальний оклад: ");
            double minOklad = double.Parse(Console.ReadLine());

            var found = File.ReadAllLines(filePath)
                .Where(line =>
                {
                    var parts = line.Split(' ');
                    if (parts.Length < 5) return false;
                    string pr = parts[1].ToLower();
                    double ok = double.Parse(parts[4]);
                    return pr.Contains(prizvyshche) && ok >= minOklad;
                });

            if (!found.Any())
                Console.WriteLine("Нічого не знайдено!");
            else
            {
                Console.WriteLine("Результати пошуку:");
                foreach (var f in found)
                    Console.WriteLine(f);
            }
        }
    }
}
