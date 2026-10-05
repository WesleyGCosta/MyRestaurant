namespace Domain.Entities
{
    public class OrderItem
    {
        public Guid IdOrder { get; private set; }
        public Guid IdProduct { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public DateTime CreateAt { get; private set; }

        public Order? Order { get; private set; }
        public Product? Product { get; private set; }
    }
}
