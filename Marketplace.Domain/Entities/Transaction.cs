using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marketplace.Domain.Enums;

namespace Marketplace.Domain.Entities
{
    public class Transaction : BaseEntity
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal MerchantAmount { get; set; }
        public string GatewayReference { get; set; } = string.Empty; // رقم العملية من اتصالات كاش
        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
        public string PaymentMethod { get; set; } = string.Empty; // WEPay / Vodafone / etc

        // Navigation
        public Order Order { get; set; } = null!;
        public MerchantPayout? Payout { get; set; }
    }
}