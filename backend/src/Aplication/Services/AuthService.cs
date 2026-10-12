using Aplication.Interface;
using Aplication.Models.Requests.Auth;
using Aplication.Models.Responses;
using Aplication.Settings;
using Domain.Common;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Aplication.Services
{
    internal class AuthService(UserManager<User> userManager, IOptions<JwtSettings> jwtSettings) 
        : IAuthService
    {
        private readonly UserManager<User> _userManager = userManager;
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

            var loginResult = GenerateJwtToken(user, roleUser);
            return loginResult;
        }

        public async Task<Result<User>> RegisterAsync(RegisterRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if(user is not null)
                return Result<User>.Failure("Email já está em uso.");

            user = new User
            {
                UserName = request.Email,
                Email = request.Email
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if(!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description);
                return Result<User>.Failure(string.Join(", ", errors));
            }

            return Result<User>.Success(user);
        }

        public Result<LoginResponse> GenerateJwtToken(User user, IEnumerable<string> roles)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email ?? ""),
                new(ClaimTypes.Name, user.UserName ?? "")
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes);

            var jwt = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds);

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);

            return Result<LoginResponse>.Success(new LoginResponse(token, expiresAt));
        }

    }
}
