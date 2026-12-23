using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task21_EnumDays : TaskBase
{
    public Task21_EnumDays() : base(
        "21. enum дни недели",
        "Описать дни недели через enum и определить тип дня.",
        "enum DayOfWeek { Monday, ..., Sunday }",
        "IsWeekend(DayOfWeek) — true для субботы и воскресенья",
        "GetRussianName(DayOfWeek) — название на русском",
        "Продемонстрировать на всех 7 днях")
    {
    }

    public override void Run()
    {
        foreach (DayOfWeek day in Enum.GetValues(typeof(DayOfWeek)))
        {
            Console.WriteLine($"{GetRussianName(day)}: выходной={IsWeekend(day)}");
        }
    }

    private enum DayOfWeek
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    private static bool IsWeekend(DayOfWeek day)
    {
        return day == DayOfWeek.Saturday || day == DayOfWeek.Sunday;
    }

    private static string GetRussianName(DayOfWeek day)
    {
        switch (day)
        {
            case DayOfWeek.Monday: return "Понедельник";
            case DayOfWeek.Tuesday: return "Вторник";
            case DayOfWeek.Wednesday: return "Среда";
            case DayOfWeek.Thursday: return "Четверг";
            case DayOfWeek.Friday: return "Пятница";
            case DayOfWeek.Saturday: return "Суббота";
            case DayOfWeek.Sunday: return "Воскресенье";
            default: return "Неизвестно";
        }
    }
}
