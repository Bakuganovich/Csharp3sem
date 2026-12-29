using System;
using System.Collections.Generic;

// Псевдоним типа (тема лабы): ShapeList = List<Shape>
using ShapeList = System.Collections.Generic.List<Shape>;

// Статический импорт (тема лабы): можно писать Sqrt(...), PI без Math.
using static System.Math;

// ================== БАЗОВЫЙ КЛАСС ==================
public abstract class Shape
{
    // Общие свойства для всех фигур
    public string Name { get; set; } = "Фигура";

    // Абстрактные свойства — каждая фигура обязана их реализовать
    public abstract double Area { get; }
    public abstract double Perimeter { get; }

    // Базовый ToString — краткая информация
    public override string ToString()
    {
        return $"{Name}: S = {Area:F2}, P = {Perimeter:F2}";
    }
}

// ================== ПРОИЗВОДНЫЕ КЛАССЫ ==================

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double w, double h)
    {
        Name = "Прямоугольник";
        Width = w;
        Height = h;
    }

    public override double Area => Width * Height;
    public override double Perimeter => 2 * (Width + Height);

    // Собственный метод только для прямоугольника
    public bool IsSquare() => Width == Height;

    // Переопределяем ToString
    public override string ToString()
    {
        return $"{Name} {Width}x{Height}: S = {Area:F2}, P = {Perimeter:F2}" +
               (IsSquare() ? " (квадрат)" : "");
    }
}

public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double r)
    {
        Name = "Круг";
        Radius = r;
    }

    public override double Area => PI * Radius * Radius;
    public override double Perimeter => 2 * PI * Radius;

    // Собственный метод
    public double Diameter => 2 * Radius;

    public override string ToString()
    {
        return $"{Name} R={Radius}: S = {Area:F2}, P = {Perimeter:F2}, D = {Diameter:F2}";
    }
}

public class Triangle : Shape
{
    public double SideA { get; set; }
    public double SideB { get; set; }
    public double SideC { get; set; }

    public Triangle(double a, double b, double c)
    {
        Name = "Треугольник";
        SideA = a;
        SideB = b;
        SideC = c;
    }

    // Формула Герона
    public override double Area
    {
        get
        {
            double p = Perimeter / 2;
            return Sqrt(p * (p - SideA) * (p - SideB) * (p - SideC));
        }
    }

    public override double Perimeter => SideA + SideB + SideC;

    // Собственный метод
    public bool IsEquilateral() => SideA == SideB && SideB == SideC;

    public override string ToString()
    {
        return $"{Name} {SideA}/{SideB}/{SideC}: S = {Area:F2}, P = {Perimeter:F2}" +
               (IsEquilateral() ? " (равносторонний)" : "");
    }
}

// ================== КЛАСС-КОНТЕЙНЕР ==================
public class Plan
{
    // Хранит фигуры ЛЮБОГО производного типа (полиморфизм)
    private ShapeList _shapes = new ShapeList();

    // Один метод добавления — принимает любой производный тип
    public void Add(Shape shape)
    {
        _shapes.Add(shape);
    }

    // Подсчёт отдельно по каждому типу
    public void GetStatistics()
    {
        int rect = 0, circ = 0, tri = 0;

        foreach (var s in _shapes)
        {
            // Проверка типа — безопасное преобразование
            if (s is Rectangle) rect++;
            else if (s is Circle) circ++;
            else if (s is Triangle) tri++;
        }

        Console.WriteLine($"RectanglesCount: {rect}");
        Console.WriteLine($"CirclesCount:    {circ}");
        Console.WriteLine($"TrianglesCount:  {tri}");
    }
}

// ================== MAIN ==================
public class Program
{
        // Принимает Shape — значит, любую производную фигуру.
    // Производный объект заменяет базовый без поломки логики.
    static void ShowInfo(Shape shape)
    {
        Console.WriteLine($"Площадь = {shape.Area:F2}, Периметр = {shape.Perimeter:F2}");
    }
    
    static void Main()
    {
        // --- Создаём экземпляры всех типов ---
        var rect1 = new Rectangle(10, 5);
        var rect2 = new Rectangle(4, 4);        // квадрат
        var circ1 = new Circle(3);
        var circ2 = new Circle(5.5);
        var tri1  = new Triangle(3, 4, 5);
        var tri2  = new Triangle(6, 6, 6);      // равносторонний

        // --- Вызываем методы на каждом ---
        Console.WriteLine("=== Объекты и их ToString ===");
        Console.WriteLine(rect1);
        Console.WriteLine(rect2);
        Console.WriteLine(circ1);
        Console.WriteLine(circ2);
        Console.WriteLine(tri1);
        Console.WriteLine(tri2);

        Console.WriteLine("\n=== Собственные методы ===");
        Console.WriteLine($"rect2.IsSquare() = {rect2.IsSquare()}");
        Console.WriteLine($"circ1.Diameter   = {circ1.Diameter}");
        Console.WriteLine($"tri2.IsEquilateral() = {tri2.IsEquilateral()}");

        // --- Класс-контейнер ---
        var plan = new Plan();
        plan.Add(rect1);
        plan.Add(rect2);
        plan.Add(circ1);
        plan.Add(circ2);
        plan.Add(tri1);
        plan.Add(tri2);

        Console.WriteLine("\n=== Статистика ===");
        plan.GetStatistics();

        // --- Проверка LSP ---
        // Функция работает с любой фигурой, не зная её точный тип
        Console.WriteLine("\n=== LSP: работаем через базовый тип ===");
        ShowInfo(rect1);
        ShowInfo(circ1);
        ShowInfo(tri1);
    }


}