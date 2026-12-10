using Application.Common;
using Application.Interface;
using Application.Models.Requests.Auth;
using Application.Models.Responses;
using Application.Settings;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Transactions;

namespace Application.Services
{
    internal class AuthService(UserManager<User> userManager, IIdentityTransactionManager identityTransactionManager, ICurrentUser currentUser, IOptions<JwtSettings> jwtSettings) 
        : IAuthService
    {
        private readonly UserManager<User> _userManager = userManager;
        private readonly IIdentityTransactionManager _identityTransactionManager = identityTransactionManager;
        private readonly ICurrentUser _currentUser = currentUser;
        private readonly JwtSettings _jwtSettings = jwtSettings.Value;


        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userManager.FindByNameAsync(request.Email) ?? await _userManager.FindByEmailAsync(request.Email);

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
            var userExisting = await _userManager.FindByEmailAsync(request.Email);
            if(userExisting is not null)
                return Result<User>.Failure("Email já está em uso.");


            if (!_currentUser.IsInRole(ERole.Admin))
                return Result<User>.Failure("Você não tem permissão para realizar essa ação.");

            return await _identityTransactionManager.ExecuteAsync(async () =>
            {
                var user = new User(request.Fistname, request.Lastname, request.Email);

                var result = await _userManager.CreateAsync(user, request.Password);
                if (!result.Succeeded)
                    return Result<User>.Failure(string.Join(", ", result.Errors.Select(e => e.Description)));

                var roleResult = await _userManager.AddToRoleAsync(user, nameof(ERole.User));
                if (!roleResult.Succeeded)
                    return Result<User>.Failure(string.Join(", ", roleResult.Errors.Select(e => e.Description)));

                return Result<User>.Success(user);
            });
        }

        public async Task<Result<User>> RegisterAdmiAsync(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString()); 
            if(user is null)
                return Result<User>.Failure("Usuário não encontrado.");

            if(!_currentUser.IsInRole(ERole.Admin))
                return Result<User>.Failure("Você não tem permissão para realizar essa ação.");

            if (await _userManager.IsInRoleAsync(user, nameof(ERole.Admin)))
                return Result<User>.Failure("Usuário já é um administrador.");

            var userResult = await _userManager.AddToRoleAsync(user, nameof(ERole.Admin));
            if (!userResult.Succeeded)
                return Result<User>.Failure(string.Join(", ", userResult.Errors.Select(e => e.Description)));

            return Result<User>.Success(user);
        }

        public Result<LoginResponse> GenerateJwtToken(User user, IEnumerable<string> roles)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, user.FullName)
            };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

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

            return Result<LoginResponse>.Success(
                new LoginResponse(
                    user.FullName, 
                    token, 
                    expiresAt));
        }

    }
}
