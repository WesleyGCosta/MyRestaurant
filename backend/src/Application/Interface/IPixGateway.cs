using Application.Common;
using Application.Models.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interface
{
    public interface IPixGateway
    {
        Task<Result<PixChargeResponse>> CreateChargeAsync(decimal amount, CancellationToken ct = default);
    }
}
