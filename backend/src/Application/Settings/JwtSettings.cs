using System.ComponentModel.DataAnnotations;

namespace Application.Settings
{
    public class JwtSettings
    {
        public const string SectionName = "Jwt";

        [Required, MinLength(32)]
        public required string Key { get; init; } = string.Empty;
        [Required]
        public required string Issuer { get; init; } = string.Empty;
        [Required]
        public required string Audience { get; init; } = string.Empty;
        [Required, Range(1, 1440)]
        public required int ExpirationInMinutes { get; init; } = 60;
    }
}
