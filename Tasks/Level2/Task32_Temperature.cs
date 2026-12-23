using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task32_Temperature : TaskBase
{
    public Task32_Temperature() : base(
        "32. Свойства с валидацией (Temperature)",
        "Класс Temperature с валидацией в set.",
        "Celsius не ниже −273.15",
        "При некорректном значении бросать ArgumentOutOfRangeException",
        "Вычисляемое свойство Fahrenheit (только get)",
        "Продемонстрировать корректное и некорректное присваивание")
    {
    }

    public override void Run()
    {
        Temperature temp = new Temperature();
        temp.Celsius = 25;
        Console.WriteLine($"25 °C = {temp.Fahrenheit:F2} °F");

        try
        {
            temp.Celsius = -300;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine($"Текущая температура: {temp.Celsius} °C, {temp.Fahrenheit:F2} °F");
    }

    private sealed class Temperature
    {
        private double _celsius;

        public double Celsius
        {
            get => _celsius;
            set
            {
                if (value < -273.15)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Температура ниже абсолютного нуля");
                }
                _celsius = value;
            }
        }

        public double Fahrenheit => _celsius * 9.0 / 5.0 + 32.0;
    }
}
