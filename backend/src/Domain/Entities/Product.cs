using Domain.Enums;

namespace Domain.Entities
{
    public class Product(string name, ProductCategory category, ProductStatus status, ProductType type, decimal price, string? description, string? image, int unit) : BaseEntity
    {
        public string Name { get; private set; } = name;
        public ProductCategory Category { get; private set; } = category;
        public ProductStatus Status { get; private set; } = status;
        public ProductType Type { get; private set; } = type;
        public decimal Price { get; private set; } = price;
        public string? Description { get; private set; } = description;
        public string? Image { get; private set; } = image;
        public int Unit { get; private set; } = unit;


        public ICollection<OrderItem>? OrderItems { get; }
    }
}
