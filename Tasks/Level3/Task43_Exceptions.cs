using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

public sealed class Task43_Exceptions : TaskBase
{
    public Task43_Exceptions() : base(
        "43. Множественные типы исключений, порядок catch",
        "Продемонстрировать порядок обработки исключений.",
        "Метод может бросить FormatException, DivideByZeroException или CustomException",
        "Несколько catch-блоков от частного к общему",
        "Продемонстрировать все три сценария",
        "В конце finally с выводом «завершено»")
    {
    }

    public override void Run()
    {
        for (int mode = 0; mode < 3; mode++)
        {
            try
            {
                ThrowByMode(mode);
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"FormatException: {ex.Message}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"DivideByZeroException: {ex.Message}");
            }
            catch (CustomException ex)
            {
                Console.WriteLine($"CustomException: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("завершено");
            }
        }
    }

    private static void ThrowByMode(int mode)
    {
        switch (mode)
        {
            case 0:
                throw new FormatException("Неверный формат");
            case 1:
                throw new DivideByZeroException("Деление на ноль");
            case 2:
                throw new CustomException("Своё исключение");
            default:
                throw new Exception("Общее исключение");
        }
    }

    private sealed class CustomException : Exception
    {
        public CustomException(string message) : base(message) { }
    }
}
