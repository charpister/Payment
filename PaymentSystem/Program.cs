using PaymentSystem;
using PaymentSystem.Strategies;

var context = new PaymentContext(new CreditCardPayment());
context.ExecutePayment(1000);

context.SetStrategy(new PayPalPayment());
context.ExecutePayment(2300);

context.SetStrategy(new CryptoPayment());
context.ExecutePayment(3500);

context.SetStrategy(new ApplePayment());
context.ExecutePayment(5000);

Console.Read();