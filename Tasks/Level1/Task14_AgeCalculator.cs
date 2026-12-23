using System.Globalization;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task14_AgeCalculator : TaskBase
{
    public Task14_AgeCalculator() : base(
        "14. Возраст по дате рождения",
        "По дате рождения вычислить точный возраст в годах, месяцах и днях.",
        "Ввод даты через DateTime.TryParseExact",
        "Учесть, что день рождения в этом году мог ещё не наступить",
        "Вывести «X лет, Y месяцев, Z дней»",
        "Некорректная дата — сообщение об ошибке")
    {
    }

    public override void Run()
    {
        string input = ConsoleHelper.ReadNonEmpty("Введите дату рождения (дд.мм.гггг): ");
        if (!DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthDate))
        {
            Console.WriteLine("Некорректная дата. Используйте формат дд.мм.гггг");
            return;
        }

        DateTime today = DateTime.Today;
        if (birthDate > today)
        {
            Console.WriteLine("Дата рождения не может быть в будущем.");
            return;
        }

        int years = today.Year - birthDate.Year;
        DateTime temp = birthDate.AddYears(years);
        if (temp > today)
        {
            years--;
            temp = birthDate.AddYears(years);
        }

        int months = 0;
        while (temp.AddMonths(1) <= today)
        {
            temp = temp.AddMonths(1);
            months++;
        }

        int days = (today - temp).Days;
        Console.WriteLine($"Возраст: {years} лет, {months} месяцев, {days} дней");
    }
}
