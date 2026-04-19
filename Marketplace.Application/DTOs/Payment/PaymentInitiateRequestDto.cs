using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Application.DTOs.Payment
{
    public class PaymentInitiateRequestDto
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
    }
}
