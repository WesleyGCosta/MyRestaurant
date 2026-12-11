using Domain.Enums;

namespace Application.Models.Requests
{
    public record PayOrderRequest
    {
        public required Guid IdOrder { get; init; }
        public required PaymentMethod Method { get; init; }
        public required decimal AmountReceived { get; init; }
    }
}
