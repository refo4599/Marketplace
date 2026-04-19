using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Interfaces.Repositories
{
    public interface IMerchantPayoutRepository : IGenericRepository<MerchantPayout>
    {
        Task<IEnumerable<MerchantPayout>> GetByMerchantAsync(Guid merchantId);
        Task<decimal> GetTotalPaidAsync(Guid merchantId);
    }
}
