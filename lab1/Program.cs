using System;

namespace project{
    class Person{
        public string name = "Ben";
        public int age = 18;
        public string email = "ben@gmail.com";
        public Person(string name)
        {
        this.name = name;
        }
        public Person(string name, int age) : this(name)
        {
        this.age = age;
        }
        public Person(string name, int age, string email) :
        this("Bob", age)
        {
        this.email = email;
        }
        }
    class Program{
    static void Main()
    {
        Person p1 = new Person("Anna");
        Person p2 = new Person("Ivan", 25);
        Person p3 = new Person("Petr", 30, "petr@mail.com");

        Console.WriteLine($"{p1.name}, {p1.age}, {p1.email}");
        Console.WriteLine($"{p2.name}, {p2.age}, {p2.email}");
        Console.WriteLine($"{p3.name}, {p3.age}, {p3.email}");
    }
    }
}
