using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Strategies
{
    public interface IPaymentStrategy
    {
        PaymentMethod Method { get; }

        decimal CalculateChange(decimal total, decimal amountReceived);
    }
}
