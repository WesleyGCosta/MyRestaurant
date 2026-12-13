using System.ComponentModel.DataAnnotations;

namespace Infra.Settings
{
    public sealed class MercadoPagoSettings
    {
        public const string SectionName = "MercadoPago";

        [Required] public string BaseUrl { get; set; } = string.Empty;
        [Required] public string AccessToken { get; set; } = string.Empty;
        [Required] public string PayerEmail { get; set; } = string.Empty;
    }
}
