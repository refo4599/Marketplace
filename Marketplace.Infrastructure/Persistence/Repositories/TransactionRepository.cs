using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marketplace.Application.Interfaces.Repositories;
using Marketplace.Domain.Entities;
using Marketplace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class TransactionRepository : GenericRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(AppDbContext context) : base(context) { }

        public async Task<Transaction?> GetByOrderIdAsync(Guid orderId)
            => await _dbSet.FirstOrDefaultAsync(x => x.OrderId == orderId);

        public async Task<Transaction?> GetByGatewayReferenceAsync(string gatewayRef)
            => await _dbSet.FirstOrDefaultAsync(x => x.GatewayReference == gatewayRef);

        public async Task<IEnumerable<Transaction>> GetByMerchantAsync(Guid merchantId)
            => await _dbSet
                .Include(x => x.Order)
                .Where(x => x.Order.Items
                    .Any(i => i.Product.MerchantId == merchantId))
                .ToListAsync();
    }
}