using System;
using System.Threading.Tasks;

namespace DbTasks
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            RunAsync().GetAwaiter().GetResult();
        }

        private static async Task RunAsync()
        {
            while (true)
            {
                Console.WriteLine("=== Практикум по БД: задания 28-30 ===");
                Console.WriteLine("1. Задание 28 — C# + SQL: SELECT сотрудников");
                Console.WriteLine("2. Задание 29 — C# + SQL: параметризованный INSERT");
                Console.WriteLine("3. Задание 30 — C# + SQL: отчёт по отделам");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите задание: ");

                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (input == "0")
                {
                    break;
                }

                try
                {
                    switch (input)
                    {
                        case "1":
                            await Task28_Select.RunAsync();
                            break;
                        case "2":
                            await Task29_Insert.RunAsync();
                            break;
                        case "3":
                            await Task30_Report.RunAsync();
                            break;
                        default:
                            Console.WriteLine("Неверный выбор.");
                            break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine("Ошибка конфигурации: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Непредвиденная ошибка: " + ex.Message);
                }

                Console.WriteLine();
                Console.Write("Нажмите Enter для возврата в меню...");
                Console.ReadLine();
            }
        }
    }
}
