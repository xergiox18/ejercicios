using System;
using System.Collections.Generic;

public interface IPaymentMethod
{
    void ProcessPayment(decimal amount);
}

public class Order
{
    public int Id { get; }
    public string Customer { get; }
    public decimal Amount { get; }
    public string Status { get; private set; } = "Pendiente";
    public string PaymentDetails { get; private set; }

    public Order(int id, string customer, decimal amount)
    {
        Id = id;
        Customer = customer;
        Amount = amount;
    }

    public void Complete(string method)
    {
        if (Status == "Pagada") throw new InvalidOperationException("Orden ya pagada.");
        Status = "Pagada";
        PaymentDetails = method;
    }
}

public class CreditCard : IPaymentMethod
{
    public void ProcessPayment(decimal amount) =>
        Console.WriteLine($"Cobrando ${amount} De tarjeta de credito...");
}

public class DigitalWallet : IPaymentMethod
{
    public void ProcessPayment(decimal amount) =>
        Console.WriteLine($"Restando ${amount} De cartera digital...");
}

public class PaymentProcessor
{
    public void Pay(Order order, IPaymentMethod method)
    {
        try
        {
            method.ProcessPayment(order.Amount);
            order.Complete(method.GetType().Name);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}

public class Store
{
    private List<Order> orders = new List<Order>();

    public void AddOrder(Order o) => orders.Add(o);

    public void ShowSummary()
    {
        decimal total = 0;
        int pendingCount = 0;

        foreach (var o in orders)
        {
            if (o.Status == "Pagado") total += o.Amount;
            else pendingCount++;
            Console.WriteLine($"Orden {o.Id}: {o.Status}");
        }
        Console.WriteLine($"Total: ${total} | Pendiente: {pendingCount}");
    }
}

class ProgramStore
{
    static void Main()
    {
        Store store = new Store();
        PaymentProcessor processor = new PaymentProcessor();

        Order o1 = new Order(01, "Sergio", 150.00m);
        Order o2 = new Order(02, "Andres", 75.50m);
        Order o3 = new Order(03, "Roberto", 200.00m);

        store.AddOrder(o1);
        store.AddOrder(o2);
        store.AddOrder(o3);

        processor.Pay(o1, new CreditCard());
        processor.Pay(o2, new DigitalWallet());
        processor.Pay(o1, new CreditCard());

        store.ShowSummary();
    }
}