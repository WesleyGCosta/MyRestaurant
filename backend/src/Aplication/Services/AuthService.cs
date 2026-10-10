using Aplication.Interface;
using Aplication.Models.Requests.Auth;
using Aplication.Models.Responses;
using Aplication.Settings;
using Domain.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Aplication.Services
{
    internal class AuthService(UserManager<IdentityUser<Guid>> userManager, IOptions<JwtSettings> jwtSettings) : IAuthService
    {
        private readonly UserManager<IdentityUser<Guid>> _userManager = userManager;
        private readonly JwtSettings _jwtSettings = jwtSettings.Value;
        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null)
                return Result<LoginResponse>.Failure("Email ou senha inválidos.");

            var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordValid)
                return Result<LoginResponse>.Failure("Email ou senha inválidos.");
            var roleUser = await _userManager.GetRolesAsync(user);

            if(roleUser.Count == 0)
                return Result<LoginResponse>.Failure("Usuário não possui função atribuída.");

            var (token, expiresAt) = GenerateJwtToken(user, roleUser);
            return Result<LoginResponse>.Success(new LoginResponse(token, expiresAt));
        }

        private (string token, DateTime expiresAt) GenerateJwtToken(IdentityUser<Guid> user, IEnumerable<string> roles)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Name, user.UserName ?? "")
            };

            foreach(var role in roles)
            {
                claims = [.. claims, new Claim(ClaimTypes.Role, role)];
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes);

            var jwt = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAt,
                signingCredentials: creds);

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);

            return (token, expiresAt);
        }

    }
}
