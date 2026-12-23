using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task26_Strategy : TaskBase
{
    public Task26_Strategy() : base(
        "26. Паттерн «Стратегия» (скидки)",
        "Реализовать калькулятор скидок через паттерн «Стратегия».",
        "IDiscountStrategy с Apply(decimal price)",
        "NoDiscount, VipDiscount (10%), PromoDiscount (20%)",
        "PriceCalculator принимает стратегию в конструкторе",
        "Продемонстрировать расчёт с каждой стратегией")
    {
    }

    public override void Run()
    {
        decimal price = 1000m;
        PriceCalculator noCalc = new PriceCalculator(new NoDiscount());
        PriceCalculator vipCalc = new PriceCalculator(new VipDiscount());
        PriceCalculator promoCalc = new PriceCalculator(new PromoDiscount());

        Console.WriteLine($"Без скидки: {noCalc.Calculate(price):F2}");
        Console.WriteLine($"VIP 10%: {vipCalc.Calculate(price):F2}");
        Console.WriteLine($"Промо 20%: {promoCalc.Calculate(price):F2}");
    }

    private interface IDiscountStrategy
    {
        decimal Apply(decimal price);
    }

    private sealed class NoDiscount : IDiscountStrategy
    {
        public decimal Apply(decimal price) => price;
    }

    private sealed class VipDiscount : IDiscountStrategy
    {
        public decimal Apply(decimal price) => price * 0.9m;
    }

    private sealed class PromoDiscount : IDiscountStrategy
    {
        public decimal Apply(decimal price) => price * 0.8m;
    }

    private sealed class PriceCalculator
    {
        private readonly IDiscountStrategy _strategy;
        public PriceCalculator(IDiscountStrategy strategy) { _strategy = strategy; }
        public decimal Calculate(decimal price) => _strategy.Apply(price);
    }
}
