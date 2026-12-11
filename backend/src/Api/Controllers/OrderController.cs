using Application.Interface;
using Application.Models.Requests.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Authorize]
    [Tags("Orders")]
    [Route("api/orders")]
    public class OrderController(IOrderService orderService) : ControllerBase
    {
        [HttpPost("create")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create(CreateOrderRequest request)
        {
            var result = await orderService.CreateOrderAsync(request);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
