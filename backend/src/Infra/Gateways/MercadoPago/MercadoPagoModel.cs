using System.Text.Json.Serialization;

namespace Infra.Gateways.MercadoPago
{
    internal sealed class MercadoPagoPixRequest
    {
        [JsonPropertyName("transaction_amount")]
        public required decimal TransactionAmount { get; init; }

        [JsonPropertyName("description")]
        public required string Description { get; init; }

        [JsonPropertyName("payment_method_id")]
        public required string PaymentMethodId { get; init; }

        [JsonPropertyName("payer")]
        public required MercadoPagoPayer Payer { get; init; }
    }

    internal sealed class MercadoPagoPayer
    {
        [JsonPropertyName("email")]
        public required string Email { get; init; }
    }

    internal sealed class MercadoPagoPaymentResponse
    {
        [JsonPropertyName("id")]
        public long Id { get; init; }

        [JsonPropertyName("point_of_interaction")]
        public MercadoPagoPointOfInteraction? PointOfInteraction { get; init; }
    }

    internal sealed class MercadoPagoPointOfInteraction
    {
        [JsonPropertyName("transaction_data")]
        public MercadoPagoTransactionData? TransactionData { get; init; }
    }

    internal sealed class MercadoPagoTransactionData
    {
        [JsonPropertyName("qr_code")]
        public string? QrCode { get; init; }
    }
}
