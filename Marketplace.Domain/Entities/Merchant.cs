using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities
{
    public class Merchant : BaseEntity
    {
        public Guid UserId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string StoreDescription { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public string WalletNumber { get; set; } = string.Empty; // رقم اتصالات كاش
        public decimal CommissionRate { get; set; } = 10; // نسبة العمولة %
        public decimal TotalEarnings { get; set; } = 0;
        public decimal PendingPayout { get; set; } = 0;
        public bool IsApproved { get; set; } = false; // الادمن يوافق

        // Navigation
        public User User { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<MerchantPayout> Payouts { get; set; } = new List<MerchantPayout>();
    }
}