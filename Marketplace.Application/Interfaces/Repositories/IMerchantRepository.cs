using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Marketplace.Domain.Entities;

namespace Marketplace.Application.Interfaces.Repositories
{
    public interface IMerchantRepository : IGenericRepository<Merchant>
    {
        Task<Merchant?> GetByUserIdAsync(Guid userId);
        Task<Merchant?> GetWithProductsAsync(Guid merchantId);
        Task<IEnumerable<Merchant>> GetApprovedMerchantsAsync();
    }
}