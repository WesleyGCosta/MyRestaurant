using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Strategies
{
    public sealed class CashPaymentStrategy : IPaymentStrategy
    {
        public PaymentMethod Method => PaymentMethod.Cash;

        public decimal CalculateChange(decimal total, decimal amountReceived)
        {
            if (amountReceived < total)
                throw new BusinessException(
                    "Valor insuficiente.",
                    nameof(amountReceived));

            return amountReceived - total;
        }
    }
}
