using System;
using System.Collections.Generic;

// п.5: собственные исключения (наследуются от Exception, имеют свои свойства)
public class TransactionException : Exception
{
    public string TxId { get; }
    public TransactionException(string msg, string id) : base(msg) => TxId = id;
}

public class InsufficientFundsException : TransactionException
{
    public decimal Need { get; }
    public InsufficientFundsException(string id, decimal need, decimal have)
        : base($"нужно {need}, есть {have}", id) => Need = need;
}

public class InvalidAmountException : TransactionException
{
    public InvalidAmountException(string id, decimal amt)
        : base($"недопустимая сумма {amt}", id) { }
}

// п.3: обобщённый процессор + п.7: регистрация обработчиков
public class TransactionProcessor<T>
{
    private decimal _balance = 1000m;
    private readonly Dictionary<Type, Action<TransactionException>> _handlers = new();

    // п.7: регистрация обработчика для конкретного типа исключения
    public void Register<TEx>(Action<TransactionException> h) where TEx : TransactionException
        => _handlers[typeof(TEx)] = h;

    public void Process(T tx, string id, decimal amount)
    {
        try
        {
            if (amount <= 0)       throw new InvalidAmountException(id, amount);
            if (amount > _balance) throw new InsufficientFundsException(id, amount, _balance);

            _balance -= amount;
            Console.WriteLine($"{id}: OK, баланс {_balance}");
        }
        catch (TransactionException ex)
        {
            // п.7: если есть обработчик для этого типа — вызвать
            if (_handlers.TryGetValue(ex.GetType(), out var h)) h(ex);
            throw;   // пробросить дальше
        }
    }
}

public class Program
{
    static void Main()
    {
        var p = new TransactionProcessor<object>();

        // п.7: регистрируем обработчик для InsufficientFundsException
        p.Register<InsufficientFundsException>(e =>
            Console.WriteLine($"  [handler] {e.Message}"));

        var txs = new (string id, decimal amt)[]
        {
            ("T1", 300), ("T2", -50), ("T3", 5000), ("T4", 200)
        };

        foreach (var (id, amt) in txs)
        {
            // п.4 + п.6: выборочная обработка своих исключений
            try { p.Process(new object(), id, amt); }
            catch (InsufficientFundsException ex) { Console.WriteLine($"  [main] {ex.Message}"); }
            catch (InvalidAmountException ex)     { Console.WriteLine($"  [main] {ex.Message}"); }
            catch (TransactionException ex)       { Console.WriteLine($"  [main] {ex.Message}"); }
        }
    }
}