using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Marketplace.Application.DTOs.Payment
{
    public class PaymentInitiateResponseDto
    {
        public bool Success { get; set; }
        public string PaymentUrl { get; set; } = string.Empty;
        public string GatewayReference { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}