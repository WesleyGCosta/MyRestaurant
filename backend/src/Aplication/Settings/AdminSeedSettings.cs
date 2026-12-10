using System.ComponentModel.DataAnnotations;

namespace Application.Settings
{
    public class AdminSeedSettings
    {
        public const string SectionName = "AdminSeed";

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$", ErrorMessage = "A senha deve conter pelo menos uma letra maiúscula, uma letra minúscula, um número e um caractere especial.")]
        public required string Password { get; set; }
    }
}
