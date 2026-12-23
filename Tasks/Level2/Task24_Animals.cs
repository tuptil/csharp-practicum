using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task24_Animals : TaskBase
{
    public Task24_Animals() : base(
        "24. ООП: Animal → Dog/Cat/Bird",
        "Построить иерархию животных и продемонстрировать полиморфизм.",
        "Абстрактный класс Animal: Name, MakeSound(), ToString()",
        "Dog, Cat, Bird — наследники",
        "Bird дополнительно имеет Fly()",
        "List<Animal> и вызов MakeSound() в цикле")
    {
    }

    public override void Run()
    {
        List<Animal> animals = new List<Animal>
        {
            new Dog("Рекс"),
            new Cat("Мурка"),
            new Bird("Кеша")
        };

        foreach (Animal animal in animals)
        {
            Console.WriteLine($"{animal}: {animal.MakeSound()}");
            if (animal is Bird bird)
            {
                Console.WriteLine(bird.Fly());
            }
        }
    }

    private abstract class Animal
    {
        public string Name { get; }
        protected Animal(string name) { Name = name; }
        public abstract string MakeSound();
        public override string ToString() => $"{GetType().Name} по имени {Name}";
    }

    private sealed class Dog : Animal
    {
        public Dog(string name) : base(name) { }
        public override string MakeSound() => "Гав";
    }

    private sealed class Cat : Animal
    {
        public Cat(string name) : base(name) { }
        public override string MakeSound() => "Мяу";
    }

    private sealed class Bird : Animal
    {
        public Bird(string name) : base(name) { }
        public override string MakeSound() => "Чирик";
        public string Fly() => $"{Name} летит";
    }
}
