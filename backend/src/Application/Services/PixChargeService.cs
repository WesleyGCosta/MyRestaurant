using Application.Common;
using Application.Interface;
using Application.Models.Responses;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Services
{
    internal class PixChargeService(IUnitOfWork unitOfWork, IPixGateway pixGateway) : IPixChargeService
    {
        public async Task<Result<PixChargeResponse>> CreateAsync(Guid idOrder, CancellationToken ct = default)
        {
            var order = await unitOfWork.OrderRepository.GetByIdWithItemsAsync(idOrder, ct);

            if (order is null)
                return Result<PixChargeResponse>.Failure("Pedido não encontrado.");

            if (order.Status != OrderStatus.Open)
                return Result<PixChargeResponse>.Failure("O pedido não está aberto.");

            return await pixGateway.CreateChargeAsync(order.Total, ct);
        }
    }
}
