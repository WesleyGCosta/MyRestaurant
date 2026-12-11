using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class OrderItem
    {
        protected OrderItem() { }
        internal OrderItem(Product product, decimal quantity)
        {
            if (product.Status != ProductStatus.Active)
                throw new BusinessException("Produto inativo.", nameof(Product));

            if (quantity <= 0)
                throw new BusinessException("A quantidade deve ser maior que zero.", nameof(Quantity));

            IdProduct = product.Id;
            Quantity = quantity;
            UnitPrice = product.Price.Amount;
            CreateAt = DateTime.UtcNow;
        }

        public decimal Total => Quantity * UnitPrice;
        public Guid IdOrder { get; private set; }
        public Guid IdProduct { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public DateTime CreateAt { get; private set; }

        public Order? Order { get; private set; }
        public Product? Product { get; private set; }
    }
}
