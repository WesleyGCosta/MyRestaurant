using Application.Interface;
using Application.Models.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/payments")]
    [Authorize]
    [ApiController]
    public class PaymentController(IPaymentService paymentService, IPixChargeService pixChargeService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Pay(PayOrderRequest request, CancellationToken ct)
        {
            var result = await paymentService.PayAsync(request, ct);

            return result.IsSuccess
                 ? Ok(result.Data)
                 : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        [HttpPost("pix/{idOrder:guid}")]
        public async Task<IActionResult> CreatePixCharge(Guid idOrder, CancellationToken ct)
        {
            var result = await pixChargeService.CreateAsync(idOrder, ct);

            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
