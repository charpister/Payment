namespace PaymentSystem.Strategies;

public sealed class PayPalPayment :  IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата {amount}$ через PayPal");
    }
}