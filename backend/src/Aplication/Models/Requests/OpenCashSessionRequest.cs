using System.ComponentModel.DataAnnotations;

namespace Aplication.Models.Requests
{
    public record OpenCashSessionRequest(
        [Required(ErrorMessage = "Valor inicial é obrigatório")]
        [Range(0, int.MaxValue, ErrorMessage = "Valor inválido!")]
        decimal OpeningAmount
    );
}
