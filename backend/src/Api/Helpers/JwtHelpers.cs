using Application.Settings;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Api.Helpers
{
    public static class JwtHelpers
    {
        public static TokenValidationParameters GetTokenValidationParameters(JwtSettings jwtSettings)
        {
            return new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings?.Issuer,
                ValidAudience = jwtSettings?.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.Key ?? string.Empty)),
                ClockSkew = TimeSpan.Zero
            };
        }
    }
}
