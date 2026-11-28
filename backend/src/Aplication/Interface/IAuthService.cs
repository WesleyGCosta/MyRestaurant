using Aplication.Common;
using Aplication.Models.Requests.Auth;
using Aplication.Models.Responses;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Aplication.Interface
{
    public interface IAuthService
    {
        public Task<Result<LoginResponse>> LoginAsync(LoginRequest request);
        Task<Result<User>> RegisterAsync(RegisterRequest request);
        Result<LoginResponse> GenerateJwtToken(User user, IEnumerable<string> roles);
    }
}
