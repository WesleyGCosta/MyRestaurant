using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Strategies
{
    public abstract class ExactAmountPaymentStrategy : IPaymentStrategy
    {
        public abstract PaymentMethod Method { get; }

        public decimal CalculateChange(decimal total, decimal amountReceived)
        {
            if (amountReceived != total)
                throw new BusinessException(
                    "O valor deve ser exato.",
                    nameof(amountReceived));

            return 0;
        }
    }
}
