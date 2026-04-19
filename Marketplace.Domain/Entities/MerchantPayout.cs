using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Marketplace.Domain.Enums;

namespace Marketplace.Domain.Entities
{
    public class MerchantPayout : BaseEntity
    {
        public Guid MerchantId { get; set; }
        public Guid TransactionId { get; set; }
        public decimal Amount { get; set; }
        public string WalletNumber { get; set; } = string.Empty;
        public PayoutStatus Status { get; set; } = PayoutStatus.Pending;
        public string? GatewayReference { get; set; } // رقم التحويل من اتصالات كاش
        public DateTime? PaidAt { get; set; }

        // Navigation
        public Merchant Merchant { get; set; } = null!;
        public Transaction Transaction { get; set; } = null!;
    }
}