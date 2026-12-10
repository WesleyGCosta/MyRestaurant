using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Paramaters
{
    public sealed record ProductData
    {
        public required string Name { get; init; }
        public required string Description { get; init; }
        public required Money Price { get; init; }
        public required ProductCategory Category { get; init; }
        public required ProductType Type { get; init; }
        public required ProductUnit Unit { get; init; }
    }
}
