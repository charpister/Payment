namespace PaymentSystem.Strategies;

public sealed class ApplePayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Оплата {amount}$ через ApplePay");
    }
}