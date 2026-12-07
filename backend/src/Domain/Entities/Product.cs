using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Product : BaseEntity
    {
        public const int NameMaxLength = 100;
        public const int DescriptionMaxLength = 500;

        protected Product() { } // EF Core
        public Product(string name, ProductCategory category, ProductType type, Money price, string description, ProductUnit unit)
        {
            Name = ValidateName(name);
            Description = ValidateDescription(description);
            Price = ValidatePrice(price);
            Category = EnsureDefined(category, nameof(Category));
            Type = EnsureDefined(type, nameof(Type));
            Unit = EnsureDefined(unit, nameof(Unit));
            Status = ProductStatus.Active;
        }
        public string Name { get; private set; } = string.Empty;
        public ProductCategory Category { get; private set; }
        public ProductStatus Status { get; private set; }
        public ProductType Type { get; private set; }
        public Money Price { get; private set; } = Money.Zero;
        public string Description { get; private set; } = string.Empty;
        public ProductUnit Unit { get; private set; }

        public void Rename(string name) => Name = ValidateName(name);

        public void Reprice(Money newPrice) => Price = ValidatePrice(newPrice);

        public void MoveToCategory(ProductCategory category)
            => Category = EnsureDefined(category, nameof(Category));

        public void UpdateDescription(string description)
            => Description = ValidateDescription(description);

        public void Activate() => Status = ProductStatus.Active;
        public void Deactivate() => Status = ProductStatus.Inactive;

        // Regras (compartilhadas entre construtor e métodos)
        private static string ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BusinessException("O nome do produto não pode ser vazio.", nameof(Name));

            name = name.Trim();

            if (name.Length > NameMaxLength)
                throw new BusinessException($"O nome deve ter no máximo {NameMaxLength} caracteres.", nameof(Name));

            return name;
        }

        private static string ValidateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new BusinessException("A descrição do produto não pode ser vazio.", nameof(Description));

            description = description.Trim();

            if (description.Length > DescriptionMaxLength)
                throw new BusinessException($"A descrição deve ter no máximo {DescriptionMaxLength} caracteres.", nameof(Description));

            return description;
        }

        private static Money ValidatePrice(Money price)
        {
            if (price is null || price.Amount <= 0)
                throw new BusinessException("O preço do produto deve ser maior que zero.", nameof(Price));

            return price;
        }

        private static T EnsureDefined<T>(T value, string field) where T : struct, Enum
        {
            if (!Enum.IsDefined(value))
                throw new BusinessException($"Valor inválido para {field}.", field);

            return value;
        }
    }
}
