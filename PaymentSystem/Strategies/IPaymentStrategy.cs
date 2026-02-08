namespace PaymentSystem.Strategies;

public interface IPaymentStrategy
{
    void Pay(decimal amount);
}