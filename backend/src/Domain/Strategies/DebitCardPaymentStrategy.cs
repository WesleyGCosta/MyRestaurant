using Domain.Enums;

namespace Domain.Strategies
{
    public sealed class DebitCardPaymentStrategy : ExactAmountPaymentStrategy
    {
        public override PaymentMethod Method => PaymentMethod.DebitCard;
    }
}
