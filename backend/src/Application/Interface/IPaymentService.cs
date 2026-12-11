using Application.Common;
using Application.Models.Requests;
using Application.Models.Responses;

namespace Application.Interface
{
    public interface IPaymentService
    {
        Task<Result<PaymentResponse>> PayAsync(PayOrderRequest request, CancellationToken ct = default);
    }
}
