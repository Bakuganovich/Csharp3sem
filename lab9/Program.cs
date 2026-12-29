using System;
using System.Collections.Generic;

// ================== БАЗОВЫЙ КЛАСС УВЕДОМЛЕНИЙ ==================
// Реализует IComparable<Notification> — чтобы можно было сортировать
public abstract class Notification : IComparable<Notification>
{
    public string Title { get; set; }        // заголовок
    public DateTime CreatedAt { get; set; }  // время создания
    public int Priority { get; set; }        // приоритет (для сортировки)

    protected Notification(string title, int priority)
    {
        Title = title;
        Priority = priority;
        CreatedAt = DateTime.Now;
    }

    // Абстрактный метод — каждый тип уведомления печатает себя по-своему
    public abstract void Show();

    // Сравнение по приоритету (чтобы работала сортировка)
    public int CompareTo(Notification? other)
    {
        if (other is null) return 1;
        return Priority.CompareTo(other.Priority);
    }

    public override string ToString() => $"{Title} (приоритет {Priority})";
}

// ================== ПРОИЗВОДНЫЕ ТИПЫ ==================

public class EmailNotification : Notification
{
    public string Email { get; set; }        // адрес получателя
    public bool HasAttachment { get; set; }

    public EmailNotification(string title, int priority, string email, bool attach = false)
        : base(title, priority)
    {
        Email = email;
        HasAttachment = attach;
    }

    // Собственный метод
    public void SendEmail()
    {
        Console.WriteLine($"  Отправка письма на {Email}" +
                          (HasAttachment ? " с вложением" : ""));
    }

    public override void Show()
    {
        Console.WriteLine($"[Email] {Title} → {Email}, приоритет {Priority}" +
                          (HasAttachment ? ", с вложением" : ""));
    }
}

public class SMSNotification : Notification
{
    public string PhoneNumber { get; set; }

    public SMSNotification(string title, int priority, string phone)
        : base(title, priority)
    {
        PhoneNumber = phone;
    }

    // Собственный метод
    public void SendSMS()
    {
        Console.WriteLine($"  Отправка SMS на {PhoneNumber}");
    }

    public override void Show()
    {
        Console.WriteLine($"[SMS] {Title} → {PhoneNumber}, приоритет {Priority}");
    }
}

public class PushNotification : Notification
{
    public string AppId { get; set; }
    public string DeviceId { get; set; }

    public PushNotification(string title, int priority, string appId, string deviceId)
        : base(title, priority)
    {
        AppId = appId;
        DeviceId = deviceId;
    }

    // Собственный метод
    public void SendPush()
    {
        Console.WriteLine($"  Push в приложение {AppId} на устройство {DeviceId}");
    }

    public override void Show()
    {
        Console.WriteLine($"[Push] {Title} → {AppId}/{DeviceId}, приоритет {Priority}");
    }
}

// ================== ОБОБЩЁННЫЙ КОНТЕЙНЕР ==================
// where T : Notification, IComparable<Notification>
//   - T обязан быть Notification (или его наследником)
//   - и уметь сравниваться (наследники наследуют IComparable от Notification)
public class NotificationContainer<T>
    where T : Notification, IComparable<Notification>
{
    private readonly List<T> _items = new List<T>();

    // Добавление элемента
    public void Add(T item)
    {
        _items.Add(item);
    }

    // Получение всех элементов
    public IReadOnlyList<T> GetAll() => _items;

    // Получение одного элемента по индексу
    public T Get(int index) => _items[index];

    // Проверка наличия элементов
    public bool IsEmpty => _items.Count == 0;
    public int Count => _items.Count;

    // Сортировка (использует CompareTo из IComparable)
    public void Sort()
    {
        _items.Sort();   // List<T>.Sort() вызывает T.CompareTo()
    }
}

// ================== ПРОГРАММА ==================
public class Program
{
    static void Main()
    {
        Console.WriteLine("=== EmailNotification контейнер ===");
        var emailBox = new NotificationContainer<EmailNotification>();
        emailBox.Add(new EmailNotification("Заказ отправлен", 3, "user@mail.ru", true));
        emailBox.Add(new EmailNotification("Скидки недели", 1, "shop@mail.ru"));
        emailBox.Add(new EmailNotification("Срочно: оплата", 5, "boss@mail.ru"));
        DemoContainer(emailBox, n => n.SendEmail());

        Console.WriteLine("\n=== SMSNotification контейнер ===");
        var smsBox = new NotificationContainer<SMSNotification>();
        smsBox.Add(new SMSNotification("Код подтверждения", 5, "+7-900-111-22-33"));
        smsBox.Add(new SMSNotification("Реклама", 1, "+7-900-444-55-66"));
        smsBox.Add(new SMSNotification("Баланс пополнен", 3, "+7-900-777-88-99"));
        DemoContainer(smsBox, n => n.SendSMS());

        Console.WriteLine("\n=== PushNotification контейнер ===");
        var pushBox = new NotificationContainer<PushNotification>();
        pushBox.Add(new PushNotification("Новое сообщение", 4, "Messenger", "dev-001"));
        pushBox.Add(new PushNotification("Обновление", 2, "Store", "dev-002"));
        pushBox.Add(new PushNotification("Оплата прошла", 5, "Bank", "dev-003"));
        DemoContainer(pushBox, n => n.SendPush());

        // ---------- ДЕМОНСТРАЦИЯ КОВАРИАНТНОСТИ ----------
        Console.WriteLine("\n=== Ковариантность ===");
        // IEnumerable<out T> ковариантен:
        // IEnumerable<EmailNotification> можно передать туда, где ждут IEnumerable<Notification>
        IEnumerable<EmailNotification> emails = emailBox.GetAll();
        ShowAllAsNotifications(emails);   // EmailNotification → Notification
    }

    // Универсальная демонстрация для контейнера любого типа
    static void DemoContainer<T>(NotificationContainer<T> box, Action<T> sendAction)
        where T : Notification, IComparable<Notification>
    {
        Console.WriteLine($"Элементов: {box.Count}, пуст: {box.IsEmpty}");

        Console.WriteLine("До сортировки:");
        foreach (var n in box.GetAll()) n.Show();

        Console.WriteLine("После сортировки (по приоритету):");
        box.Sort();
        foreach (var n in box.GetAll()) n.Show();

        Console.WriteLine("Вызов собственного метода первого элемента:");
        sendAction(box.Get(0));
    }

    // Принимает IEnumerable<Notification> — сюда можно передать
    // IEnumerable<EmailNotification> благодаря ковариантности
    static void ShowAllAsNotifications(IEnumerable<Notification> items)
    {
        Console.WriteLine("Все уведомления через базовый тип Notification:");
        foreach (Notification n in items)
            n.Show();
    }
}