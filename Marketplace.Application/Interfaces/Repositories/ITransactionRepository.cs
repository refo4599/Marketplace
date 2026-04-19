using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Interfaces.Repositories
{
    public interface ITransactionRepository : IGenericRepository<Transaction>
    {
        Task<Transaction?> GetByOrderIdAsync(Guid orderId);
        Task<Transaction?> GetByGatewayReferenceAsync(string gatewayRef);
        Task<IEnumerable<Transaction>> GetByMerchantAsync(Guid merchantId);
    }
}
