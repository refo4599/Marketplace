using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marketplace.Application.DTOs.Payment;

namespace Marketplace.Application.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<PaymentInitiateResponseDto> InitiatePaymentAsync(PaymentInitiateRequestDto request);
        Task<bool> HandleWebhookAsync(string payload, string signature);
        Task<bool> SendPayoutAsync(Guid merchantId, decimal amount, string walletNumber);
    }
}