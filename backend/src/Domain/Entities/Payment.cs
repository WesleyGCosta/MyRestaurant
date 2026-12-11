using Domain.Enums;
using Domain.Parameters;
using System.Threading.Channels;

namespace Domain.Entities
{
    public class Payment : BaseEntity
    {
        protected Payment() { }

        public Guid IdOrder { get; private set; }
        public PaymentStatus Status { get; private set; }
        public decimal AmountReceived { get; private set; }
        public decimal Amount { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }
        public DateTime PaymentAt { get; private set; }

        public Order? Order { get; private set; }

        internal Payment(Order order, PaymentData paymentData)
        {
            IdOrder = order.Id;
            Amount = order.Total;
            AmountReceived = paymentData.AmountReceived;
            PaymentMethod = paymentData.Method;
            Status = PaymentStatus.Approved;
            PaymentAt = DateTime.UtcNow;
        }
    }
}
