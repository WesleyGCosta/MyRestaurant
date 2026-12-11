using Domain.Enums;
using Domain.Exceptions;
using Domain.Parameters;

namespace Domain.Entities
{
    public class Order : BaseEntity
    {
        private readonly List<OrderItem> _orderItems = [];
        private readonly List<Payment> _payments = [];


        protected Order() { }

        internal Order(Guid idCashSession)
        {
            IdCashSession = idCashSession;
            Status = OrderStatus.Open;
        }

        public Guid IdCashSession { get; private set; }
        public Guid? IdTable { get; private set; }
        public OrderStatus Status { get; private set; }
        public Table? Table { get; private set; }
        public decimal Total => _orderItems.Sum(item => item.Total);

        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems;
        public IReadOnlyCollection<Payment> Payments => _payments;

        internal void AssignTable(Guid idTable) => IdTable = idTable;

        public void AddItem(Product product, decimal quantity)
        {
            if (Status != OrderStatus.Open)
                throw new BusinessException("O pedido não está aberto.", nameof(Status));

            _orderItems.Add(new OrderItem(product, quantity));
        }

        public void Pay(PaymentData paymentData)
        {
            if (Status != OrderStatus.Open)
                throw new BusinessException(
                    "O pedido não está aberto.",
                    nameof(Status));

            _payments.Add(new Payment(this, paymentData));

            Status = OrderStatus.Paid;
        }
    }
}
