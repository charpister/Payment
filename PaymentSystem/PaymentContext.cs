using PaymentSystem.Strategies;

namespace PaymentSystem;

public class PaymentContext(IPaymentStrategy paymentStrategy)
{
    private IPaymentStrategy _paymentStrategy = paymentStrategy;

    public void SetStrategy(IPaymentStrategy paymentStrategy)
    {
        _paymentStrategy = paymentStrategy;
    }
    
    public void ExecutePayment(decimal amount)
    {
        _paymentStrategy.Pay(amount);
    }
}