using Domain.Enums;

namespace Domain.Parameters
{
    public class PaymentData
    {
        public PaymentMethod Method { get; init; }
        public decimal AmountReceived { get; init; }
    }
}
