namespace PaymentSystem.Strategies;

public sealed class CryptoPayment :  IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата {amount}$ криптой");
    }
}