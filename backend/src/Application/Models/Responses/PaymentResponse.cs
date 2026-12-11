using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Models.Responses
{
    public record PaymentResponse(decimal Total, decimal Change);
}
