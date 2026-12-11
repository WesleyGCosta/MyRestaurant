using Application.Common;
using Application.Interface;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Interfaces;
using Domain.Parameters;
using Domain.Strategies;

namespace Application.Services
{
    internal class PaymentService(IUnitOfWork unitOfWork, IEnumerable<IPaymentStrategy> strategies) : IPaymentService
    {
        public async Task<Result<PaymentResponse>> PayAsync(PayOrderRequest request, CancellationToken ct)
        {
            var order = await unitOfWork.OrderRepository.GetByIdWithItemsAsync(request.IdOrder, ct);

            if (order is null)
                return Result<PaymentResponse>.Failure("Pedido não encontrado.");

            var strategy = strategies.FirstOrDefault( s => s.Method == request.Method);

            if (strategy is null)
                return Result<PaymentResponse>.Failure("Forma de pagamento inválida.");

            var change = strategy.CalculateChange(order.Total, request.AmountReceived);

            var paymentData = new PaymentData
            {
                Method = request.Method,
                AmountReceived = request.AmountReceived
            };

            order.Pay(paymentData);

            await unitOfWork.CommitAsync(ct);

            return Result<PaymentResponse>.Success(new PaymentResponse(order.Total, change));
        }
    }

}
