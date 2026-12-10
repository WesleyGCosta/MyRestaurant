using Application.Interface;
using Domain.Enums;
using System.Security.Claims;

namespace Api.Identity
{
    public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
    {
        private readonly ClaimsPrincipal? _principal = httpContextAccessor.HttpContext?.User ?? new ClaimsPrincipal();
        public Guid Id => Guid.TryParse(_principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
        public bool IsInRole(ERole role) => _principal?.IsInRole(role.ToString()) ?? false;
    }
}
