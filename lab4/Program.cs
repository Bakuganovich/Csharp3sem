using System;

public class Employee
{
    // 1. Свойство типа string — короткая запись (авто-свойство)
    public string Name { get; set; }

    // 2. Свойство типа string — полная запись (с backing-полем, геттером и сеттером)
    private string _department;
    public string Department
    {
        get { return _department; }
        set { _department = value; }
    }

    // 3. Свойство типа int — полная запись, запрещает отрицательные значения
    private int _age;
    public int Age
    {
        get { return _age; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Возраст не может быть отрицательным.");
            _age = value;
        }
    }

    // 4. Вычисляемое свойство bool: true, если Age < 25, иначе false
    public bool IsYoung
    {
        get { return _age < 25; }
    }

    public Employee(string name, string department, int age)
    {
        Name = name;
        Department = department;
        Age = age;
    }

    // Перегруженный метод 1: возвращает строку со значениями всех свойств
    public string GetInfo()
    {
        return GetInfo(true);
    }

    // Перегруженный метод 2: с флагом, включать ли int-свойства
    // (а вместе с ними и вычисляемое bool-свойство, зависящее от Age)
    public string GetInfo(bool includeIntProperty)
    {
        if (includeIntProperty)
        {
            return $"Имя: {Name}, Отдел: {Department}, Возраст: {Age}, Молодой: {IsYoung}";
        }
        return $"Имя: {Name}, Отдел: {Department}";
    }
}

// Демонстрация работы
public class Program
{
    public static void Main()
    {
        var emp = new Employee("Иван Петров", "Разработка", 22);

        Console.WriteLine(emp.GetInfo());
        // Имя: Иван Петров, Отдел: Разработка, Возраст: 22, Молодой: True

        Console.WriteLine(emp.GetInfo(false));
        // Имя: Иван Петров, Отдел: Разработка

        emp.Age = 30;
        Console.WriteLine(emp.GetInfo());
        // Имя: Иван Петров, Отдел: Разработка, Возраст: 30, Молодой: False

        try
        {
            emp.Age = -5; // выбросит исключение
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}