using Application.Common;
using Application.Interface;
using Application.Models.Requests.Order;
using Application.Models.Responses;
using Domain.Builders;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services
{
    internal class OrderService(IUnitOfWork unitOfWork) : IOrderService
    {
        public async Task<Result<OrderResponse>> CreateOrderAsync(CreateOrderRequest createOrderRequest, CancellationToken ct = default)
        {
            var build = await BuildOrderAsync(createOrderRequest, ct);
            if (build.IsFailure)
                return Result<OrderResponse>.Failure(build.Message!);

            var order = build.Data!;
            await unitOfWork.OrderRepository.AddAsync(order, ct);
            await unitOfWork.CommitAsync(ct);

            return Result<OrderResponse>.Success(new OrderResponse(order.Id, order.Total));
        }

        private async Task<Result<Order>> BuildOrderAsync(CreateOrderRequest request, CancellationToken ct)
        {
            var session = await unitOfWork.CashSessionRepository.GetOpenSessionAsync(ct);
            if (session is null)
                return Result<Order>.Failure("Não há caixa aberto.");

            var builder = new OrderBuilder(session.Id);

            if (request.IdTable is { } idTable)
                builder.ForTable(idTable);

            var products = await LoadProductsAsync(request.Items, ct);

            foreach (var item in request.Items)
            {
                if (!products.TryGetValue(item.IdProduct, out var product))
                    return Result<Order>.Failure("Produto não encontrado.");

                builder.AddItem(product, item.Quantity);
            }

            return Result<Order>.Success(builder.Build());
        }

        private async Task<Dictionary<Guid, Product>> LoadProductsAsync(
            IReadOnlyList<OrderItemRequest> items, CancellationToken ct)
        {
            var ids = items.Select(item => item.IdProduct).Distinct().ToList();
            var products = await unitOfWork.ProductRepository.GetAllByIds(ids, ct);
            return products.ToDictionary(product => product.Id);
        }
    }
}