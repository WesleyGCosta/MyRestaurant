using Application.Interface;
using Application.Models.Requests.Auth;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Tags("Authentication")]
    [Route("api/auth")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await authService.LoginAsync(request);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status401Unauthorized);
        }

        [HttpPost("register")]
        [Authorize(Policy = nameof(ERole.Admin))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var result = await authService.RegisterAsync(request);
            return result.IsSuccess
                ? Ok(result.Data)
                : Problem(detail: result.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }
}
