using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Aplication.Models.Requests.Auth
{
    public record LoginRequest(
        [Required(ErrorMessage = "Email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        string Email,
        [Required(ErrorMessage = "Senha é obrigatória")]
        string Password
    );
}
