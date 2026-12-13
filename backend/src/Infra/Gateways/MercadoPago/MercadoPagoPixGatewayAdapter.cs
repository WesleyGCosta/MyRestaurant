using Application.Common;
using Application.Interface;
using Application.Models.Responses;
using Infra.Settings;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace Infra.Gateways.MercadoPago
{
    internal sealed class MercadoPagoPixGatewayAdapter(
        HttpClient httpClient,
        IOptions<MercadoPagoSettings> options) : IPixGateway
    {
        public async Task<Result<PixChargeResponse>> CreateChargeAsync(decimal amount, CancellationToken ct = default)
        {
            var response = await SendAsync(BuildRequest(amount), ct);

            return ToResult(response);
        }

        private MercadoPagoPixRequest BuildRequest(decimal amount) => new()
        {
            TransactionAmount = Math.Round(amount, 2),
            Description = "Restaurant order",
            PaymentMethodId = "pix",
            Payer = new MercadoPagoPayer { Email = options.Value.PayerEmail }
        };

        private async Task<MercadoPagoPaymentResponse?> SendAsync(MercadoPagoPixRequest request, CancellationToken ct)
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, "v1/payments")
            {
                Content = JsonContent.Create(request)
            };
            message.Headers.Add("X-Idempotency-Key", Guid.NewGuid().ToString());

            try
            {
                using var response = await httpClient.SendAsync(message, ct);

                return response.IsSuccessStatusCode
                    ? await response.Content.ReadFromJsonAsync<MercadoPagoPaymentResponse>(ct)
                    : null;
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        private static Result<PixChargeResponse> ToResult(MercadoPagoPaymentResponse? response)
        {
            var copyAndPaste = response?.PointOfInteraction?.TransactionData?.QrCode;

            return response is null || copyAndPaste is null
                ? Result<PixChargeResponse>.Failure("O gateway recusou a cobrança.")
                : Result<PixChargeResponse>.Success(new PixChargeResponse(response.Id.ToString(), copyAndPaste));
        }
    }
}
