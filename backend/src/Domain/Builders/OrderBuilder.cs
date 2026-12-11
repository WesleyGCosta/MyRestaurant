
using Domain.Entities;
using Domain.Exceptions;

namespace Domain.Builders
{
    public sealed class OrderBuilder(Guid idCashSession) : IOrderBuilder
    {
        private readonly Order _order = new(idCashSession);

        public IOrderBuilder ForTable(Guid idTable)
        {
            _order.AssignTable(idTable);
            return this;
        }

        public IOrderBuilder AddItem(Product product, decimal quantity)
        {
            _order.AddItem(product, quantity);
            return this;
        }

        public Order Build() => _order.OrderItems.Count > 0
            ? _order
            : throw new BusinessException("O pedido precisa de ao menos um item.", nameof(Order));
    }
}
