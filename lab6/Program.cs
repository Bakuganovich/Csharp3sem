using System;

// Класс из пункта 1
public class Person
{
    // 11. Подавляем предупреждение CS8618: свойство string, инициализированное null!
    public string Name { get; set; } = null!;   // обычный string (не может быть null)
    public int Age { get; set; }                 // обычный int
    public double Weight { get; set; }           // обычный double
    public string? Nickname { get; set; }        // string, допускающий null
    public int? Height { get; set; }             // int, допускающий null
    public double? Score { get; set; }           // double, допускающий null
}

public class Program
{
    // 2. Метод вывода информации об объекте
    static void PrintPerson(Person p)
    {
        Console.WriteLine("=== Информация о человеке ===");
        Console.WriteLine($"Name:     {(p.Name is null     ? "данные отсутствуют" : p.Name)}");
        Console.WriteLine($"Age:      {p.Age}");
        Console.WriteLine($"Weight:   {p.Weight}");
        Console.WriteLine($"Nickname: {(p.Nickname is null ? "данные отсутствуют" : p.Nickname)}");
        Console.WriteLine($"Height:   {(p.Height   is null ? "данные отсутствуют" : p.Height.ToString())}");
        Console.WriteLine($"Score:    {(p.Score    is null ? "данные отсутствуют" : p.Score.ToString())}");
        Console.WriteLine();
    }

    // 8. Функция с ??=
    static void SetDefaultNickname(Person p)
    {
        p.Nickname ??= "Без ника";   // присвоит, только если Nickname == null
    }

    // 9. Функция с ?.   (экземпляр может быть null)
    static string GetNameSafe(Person? p)
    {
        return p?.Name ?? "CONST_NO_PERSON";
    }

    // 10. Функция с ??  (свойство может быть null)
    static int GetHeightSafe(Person p)
    {
        return p.Height ?? -1;       // если Height == null → вернёт -1
    }

    static void Main()
    {
        // 3. Несколько экземпляров с разными значениями
        Person p1 = new Person { Name = "Иван",  Age = 25, Weight = 75.5, Nickname = "Vanya", Height = 180, Score = 4.5 };
        Person p2 = new Person { Name = "Мария", Age = 30, Weight = 60.0, Nickname = null,    Height = null, Score = null };
        Person p3 = new Person { Name = "Пётр",  Age = 0,  Weight = 0.0,  Nickname = "Petya", Height = 0,   Score = 0.0 };

        // 4. Последовательно вызываем метод
        PrintPerson(p1);
        PrintPerson(p2);
        PrintPerson(p3);

        // 5. Присвоение null свойству string (не-nullable)
        // p1.Name = null;   // предупреждение CS8625 (компилируется)
        p1.Name = null!;     // ! подавляет предупреждение, но в рантайме Name == null

        // 6. Присвоение null свойству int/double
        // p1.Age    = null;    // ошибка компиляции CS0037
        // p1.Age    = null!;   // тоже ошибка CS0037
        // p1.Weight = null;    // ошибка CS0037
        // p1.Weight = null!;   // тоже ошибка CS0037

        // int с длиной строки первого string-свойства (используем p3 с валидным Name)
        int len = p3.Name!.Length;   // ! — «компилятор, поверь, строка не null»
        Console.WriteLine($"Длина Name у p3 = {len}");

        // 8. ??=
        SetDefaultNickname(p2);
        Console.WriteLine($"Nickname у p2 после ??= : {p2.Nickname}");

        // 9. ?.
        Console.WriteLine($"GetNameSafe(p3)   = {GetNameSafe(p3)}");
        Console.WriteLine($"GetNameSafe(null) = {GetNameSafe(null)}");

        // 10. ??
        Console.WriteLine($"GetHeightSafe(p1) = {GetHeightSafe(p1)}");
        Console.WriteLine($"GetHeightSafe(p2) = {GetHeightSafe(p2)}");

        /* ----------------------------------------------------------
         * 7. Объяснение пунктов 5 и 6:
         *
         * Пункт 5. string — ссылочный тип. В nullable-контексте присвоение
         *   null в non-nullable свойство компилируется, но даёт предупреждение
         *   CS8625 («Не удаётся преобразовать литерал null в тип string,
         *   не допускающий значения null»).
         *   Оператор ! (null-forgiving) подавляет это предупреждение, но
         *   НЕ добавляет никаких проверок во время выполнения — в рантайме
         *   свойство Name действительно станет null, и обращение к его
         *   членам (например, Name.Length) приведёт к NullReferenceException.
         *
         * Пункт 6. int и double — значимые типы (value types). Присвоить
         *   им null нельзя вообще: это ошибка компиляции CS0037
         *   («Не удаётся преобразовать null в тип int, так как он является
         *   значимым типом, не допускающим значения null»). Оператор !
         *   здесь НЕ помогает, потому что он не меняет тип null-литерала —
         *   он лишь подавляет предупреждения nullable-анализатора.
         *   Чтобы хранить null в int/double, нужно использовать
         *   обнуляемые типы int? / double?.
         * ---------------------------------------------------------- */
    }
}
