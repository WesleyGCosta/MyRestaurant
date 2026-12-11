
using Domain.Entities;

namespace Domain.Builders
{
    public interface IOrderBuilder
    {
        IOrderBuilder ForTable(Guid idTable);
        IOrderBuilder AddItem(Product product, decimal quantity);
        Order Build();
    }
}
