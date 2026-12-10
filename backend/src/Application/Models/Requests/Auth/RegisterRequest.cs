using System.ComponentModel.DataAnnotations;

namespace Application.Models.Requests.Auth
{
    public record RegisterRequest(
        [Required(ErrorMessage = "O nome é obrigatório.")]
        string Fistname,
        [Required(ErrorMessage = "O sobrenome é obrigatório.")]
        string Lastname,
        [Required(ErrorMessage = "O email é obrigatório.")]
        [EmailAddress(ErrorMessage = "O email fornecido não é válido.")]
        string Email,
        [Required(ErrorMessage = "A senha é obrigatória.")]
        [MinLength(6, ErrorMessage = "A senha deve ter no mínimo 6 caracteres.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$", ErrorMessage = "A senha deve conter pelo menos uma letra maiúscula, uma letra minúscula, um número e um caractere especial.")]
        string Password
    );
}
