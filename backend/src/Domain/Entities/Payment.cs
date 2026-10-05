using Domain.Enums;

namespace Domain.Entities
{
    public class Payment : BaseEntity
    {
        public Guid IdOrder { get; private set; }
        public int Status { get; private set; }
        public decimal Amount { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }
        public DateTime PaymentAt { get; private set; }

        public Order? Order { get; private set; }
    }
}
