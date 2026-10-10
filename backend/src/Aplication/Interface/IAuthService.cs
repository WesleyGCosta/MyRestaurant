using Aplication.Models.Requests.Auth;
using Aplication.Models.Responses;
using Domain.Common;

namespace Aplication.Interface
{
    public interface IAuthService
    {
        public Task<Result<LoginResponse>> LoginAsync(LoginRequest request);
    }
}
