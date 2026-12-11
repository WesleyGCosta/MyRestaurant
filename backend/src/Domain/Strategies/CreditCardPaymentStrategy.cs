using Domain.Enums;

namespace Domain.Strategies
{
    public sealed class CreditCardPaymentStrategy : ExactAmountPaymentStrategy
    {
        public override PaymentMethod Method => PaymentMethod.CreditCard;
    }
}
