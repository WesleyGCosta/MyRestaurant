using Application.Interface;
using Application.Models.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Authorize]
    [Tags("CashSession")]
    [Route("api/cash-sessions")]
    public class CashSessionController(ICashSessionService cashSessionService, ICurrentUser currentUser) : ControllerBase
    {
        [HttpPost("open")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Open(OpenCashSessionRequest request)
        {
            var result = await cashSessionService.OpenCashSessionAsync(currentUser.Id, request);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        [HttpPut("close")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Close(OpenCashSessionRequest request)
        {
            var result = await cashSessionService.CloseCashSessionAsync(currentUser.Id, request.OpeningAmount);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
