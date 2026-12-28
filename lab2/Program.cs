using System;

namespace LabStructsAndClasses
{
    // Структура — значимый тип. Копируется по значению.
    public struct GeoPoint
    {
        public double X { get; set; }
        public double Y { get; set; }

        public GeoPoint(double x, double y)
        {
            X = x;
            Y = y;
        }

        public void Move(double dx, double dy)
        {
            X += dx;
            Y += dy;
        }

        public override string ToString() => $"({X:F2}; {Y:F2})";
    }

    // Класс — ссылочный тип.
    public class DeliveryOrder
    {
        public int Id { get; set; }
        public GeoPoint Destination { get; set; } // структура внутри класса
        public double Weight { get; set; }
        public string Status { get; set; }

        public DeliveryOrder(int id, GeoPoint destination, double weight, string status)
        {
            Id = id;
            Destination = destination;
            Weight = weight;
            Status = status;
        }

        // Копия класса с изменённым весом
        public DeliveryOrder CloneWithNewWeight(double newWeight)
        {
            return new DeliveryOrder(Id, Destination, newWeight, Status);
        }

        // Копия класса с изменённым статусом
        public DeliveryOrder CloneWithNewStatus(string newStatus)
        {
            return new DeliveryOrder(Id, Destination, Weight, newStatus);
        }

        public override string ToString() =>
            $"Заказ #{Id}: пункт {Destination}, вес {Weight:F2} кг, статус '{Status}'";
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Демонстрация структуры (значимый тип) ===");
            GeoPoint p1 = new GeoPoint(1, 2);
            Console.WriteLine($"p1 = {p1}");

            // Копирование структуры через with
            GeoPoint p2 = p1 with { X = 10 };
            Console.WriteLine($"p2 = {p2} (создана через with)");
            p2.Move(5, 5);
            Console.WriteLine($"p2 после Move: {p2}");
            Console.WriteLine($"p1 не изменилась: {p1}");

            // Присваивание структуры копирует значение
            GeoPoint p3 = p1;
            p3.X = 100;
            Console.WriteLine($"p3 = {p3}, p1 = {p1} (присваивание структуры — копия)");

            Console.WriteLine("\n=== Демонстрация класса (ссылочный тип) ===");
            DeliveryOrder order1 = new DeliveryOrder(101, new GeoPoint(3, 4), 12.5, "Новый");
            Console.WriteLine($"order1 = {order1}");

            // Присваивание класса копирует ссылку
            DeliveryOrder order2 = order1;
            order2.Status = "В пути";
            order2.Destination = new GeoPoint(50, 50);
            Console.WriteLine($"order1 после изменения order2 = {order1}");
            Console.WriteLine($"order2 = {order2}");
            Console.WriteLine("Оба ссылаются на один объект!");

            // Копирование класса с изменёнными параметрами через метод
            DeliveryOrder order3 = order1.CloneWithNewWeight(20.0);
            order3.Status = "Отменён";
            Console.WriteLine($"\norder3 (клон с новым весом) = {order3}");
            Console.WriteLine($"order1 не изменился = {order1}");

            Console.WriteLine("\n=== Сборщик мусора ===");
            Console.WriteLine($"Поколение 0: {GC.CollectionCount(0)}");
            Console.WriteLine($"Поколение 1: {GC.CollectionCount(1)}");
            Console.WriteLine($"Поколение 2: {GC.CollectionCount(2)}");
            Console.WriteLine($"Всего памяти: {GC.GetTotalMemory(false)} байт");

            // Создадим временные объекты
            for (int i = 0; i < 10000; i++)
            {
                var temp = new DeliveryOrder(i, new GeoPoint(i, i), i, "temp");
            }
            Console.WriteLine($"После создания объектов память: {GC.GetTotalMemory(false)} байт");
            Console.WriteLine($"Сборок 0 поколения: {GC.CollectionCount(0)}");

            // Ручной вызов GC (обычно не рекомендуется без необходимости)
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Console.WriteLine($"После GC.Collect память: {GC.GetTotalMemory(true)} байт");

            Console.ReadLine();
        }
    }
}
