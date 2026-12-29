using System;

// ================== АБСТРАКТНЫЙ КЛАСС ==================
public abstract class Animal
{
    // Обычное (не абстрактное) свойство — общее для всех
    public string Name { get; set; }

    // Абстрактные свойства — каждый наследник обязан реализовать
    public abstract string Species { get; }      // вид животного
    public abstract double Weight { get; }       // вес, кг

    protected Animal(string name)
    {
        Name = name;
    }

    // Абстрактные методы — каждый наследник реализует по-своему
    public abstract void MakeSound();
    public abstract void Move();

    // Обычный метод — общий для всех, использует абстрактные члены
    public void Introduce()
    {
        Console.WriteLine($"{Name} ({Species}), вес {Weight:F1} кг");
    }
}

// ================== ПРОИЗВОДНЫЕ КЛАССЫ ==================

public class Dog : Animal
{
    // Собственное свойство
    public string Breed { get; set; }

    public Dog(string name, string breed, double weight) : base(name)
    {
        Breed = breed;
        _weight = weight;
    }

    private double _weight;

    public override string Species => "Собака";
    public override double Weight => _weight;

    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Гав-гав!");
    }

    public override void Move()
    {
        Console.WriteLine($"{Name} бежит на четырёх лапах.");
    }

    // Собственный метод
    public void Fetch()
    {
        Console.WriteLine($"{Name} приносит мяч.");
    }
}

public class Cat : Animal
{
    // Собственное свойство
    public bool IsIndoor { get; set; }

    private double _weight;

    public Cat(string name, bool indoor, double weight) : base(name)
    {
        IsIndoor = indoor;
        _weight = weight;
    }

    public override string Species => "Кошка";
    public override double Weight => _weight;

    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Мяу!");
    }

    public override void Move()
    {
        Console.WriteLine($"{Name} крадётся мягко и бесшумно.");
    }

    // Собственный метод
    public void Purr()
    {
        Console.WriteLine($"{Name} мурлычет.");
    }
}

public class Bird : Animal
{
    // Собственное свойство
    public double WingSpan { get; set; }   // размах крыльев, см

    private double _weight;

    public Bird(string name, double wingSpan, double weight) : base(name)
    {
        WingSpan = wingSpan;
        _weight = weight;
    }

    public override string Species => "Птица";
    public override double Weight => _weight;

    public override void MakeSound()
    {
        Console.WriteLine($"{Name}: Чирик-чирик!");
    }

    public override void Move()
    {
        Console.WriteLine($"{Name} летит (размах крыльев {WingSpan} см).");
    }

    // Собственный метод
    public void BuildNest()
    {
        Console.WriteLine($"{Name} вьёт гнездо.");
    }
}

// ================== PROGRAM ==================
public class Program
{
    // Функция с аргументом типа абстрактного класса
    static void DescribeAnimal(Animal animal)
    {
        Console.WriteLine("----");
        animal.Introduce();     // обычный метод базового класса
        animal.MakeSound();     // абстрактный метод
        animal.Move();          // абстрактный метод
    }

    static void Main()
    {
        // Создаём экземпляры наследников
        var dog  = new Dog("Рекс", "Овчарка", 32.5);
        var cat  = new Cat("Мурка", true, 4.2);
        var bird = new Bird("Кеша", 25.0, 0.3);

        // Вызываем функцию несколько раз с разными наследниками
        DescribeAnimal(dog);
        DescribeAnimal(cat);
        DescribeAnimal(bird);

        // Проверяем собственные методы наследников
        Console.WriteLine("\n=== Собственные методы ===");
        dog.Fetch();
        cat.Purr();
        bird.BuildNest();
    }
}