namespace PaymentSystem.Strategies;

public sealed class CreditCardPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата {amount}$ картой");
    }
}