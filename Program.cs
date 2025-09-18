class Program
{
    static void Main()
    {
        CreditCardPayment creditCard = new CreditCardPayment();
        MobilePayment mobile = new MobilePayment();

        creditCard.ProcessPayment(100.50m);
        mobile.ProcessPayment(75.25m);

        creditCard.ProcessPayment(-10m);
    }
}

public interface IPayment
{
    void ProcessPayment(decimal amount);
    bool ValidatePayment(decimal amount);
}

public class CreditCardPayment : IPayment
{
    public Guid PaymentId { get; } = Guid.NewGuid();

    public void ProcessPayment(decimal amount)
    {
        if (ValidatePayment(amount))
        {
            Console.WriteLine("Credit Card Payment Processed. Amount: " + amount + ", Payment ID: " + PaymentId);
        }
        else
        {
            Console.WriteLine("Credit Card Payment Failed. Invalid Amount.");
        }
    }

    public bool ValidatePayment(decimal amount)
    {
        return amount > 0;
    }
}

public class MobilePayment : IPayment
{
    public Guid PaymentId { get; } = Guid.NewGuid();

    public void ProcessPayment(decimal amount)
    {
        if (ValidatePayment(amount))
        {
            Console.WriteLine("Mobile Payment Processed. Amount: " + amount + ", Payment ID: " + PaymentId);
        }
        else
        {
            Console.WriteLine("Mobile Payment Failed. Invalid Amount.");
        }
    }

    public bool ValidatePayment(decimal amount)
    {
        return amount > 0;
    }
}
