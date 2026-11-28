using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities
{
    public class Product : BaseEntity
    {
        public Product(string name, ProductCategory category, ProductType type, decimal price, string description, ProductUnit unit)
        {
            ChangePrice(price);
            ChangeName(name);
            ChangeUnit(unit);
            ChangeCategory(category);
            ChangeType(type);
            ChangeDescription(description);
        }
        public string Name { get; private set; } = null!;
        public ProductCategory Category { get; private set; }
        public ProductStatus Status { get; private set; } = ProductStatus.Active;
        public ProductType Type { get; private set; }
        public decimal Price { get; private set; }
        public string Description { get; private set; } = null!;
        public ProductUnit Unit { get; private set; }

        public void ChangeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BusinessException("O nome do produto não pode ser vazio.", nameof(Name));
            Name = name;
        }

        public void ChangePrice(decimal price)
        {
            if (price < 0)
                throw new BusinessException("O Preço não pode ser negativo.", nameof(Price));
            Price = price;
        }

        public void ChangeUnit(ProductUnit unit)
        {
            Unit = unit;
        }

        public void ChangeCategory(ProductCategory category) => Category = category;
        public void ChangeType(ProductType type) => Type = type;
       
        public void ChangeDescription(string description) => Description = description;

        public void Activate() => Status = ProductStatus.Active;
        public void Deactivate() => Status = ProductStatus.Inactive;

    }
}
