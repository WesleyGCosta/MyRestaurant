using Application.Common;
using Application.Models.Requests.Auth;
using Application.Models.Responses;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Application.Interface
{
    public interface IAuthService
    {
        public Task<Result<LoginResponse>> LoginAsync(LoginRequest request);
        Task<Result<User>> RegisterAsync(RegisterRequest request);
        Result<LoginResponse> GenerateJwtToken(User user, IEnumerable<string> roles);
    }
}
