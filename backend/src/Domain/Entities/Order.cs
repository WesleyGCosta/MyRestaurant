using Domain.Enums;

namespace Domain.Entities
{
    public class Order : BaseEntity
    {
        public Guid IdCashSession { get; private set; }
        public Guid? IdTable { get; private set; }
        public OrderStatus Status { get; private set; }

        public Table? Table { get; private set; }

        public ICollection<OrderItem> OrderItems { get; private set; } = [];

    }
}
