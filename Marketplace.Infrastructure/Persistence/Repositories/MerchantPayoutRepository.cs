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
    public class MerchantPayoutRepository : GenericRepository<MerchantPayout>, IMerchantPayoutRepository
    {
        public MerchantPayoutRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<MerchantPayout>> GetByMerchantAsync(Guid merchantId)
            => await _dbSet
                .Where(x => x.MerchantId == merchantId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

        public async Task<decimal> GetTotalPaidAsync(Guid merchantId)
            => await _dbSet
                .Where(x => x.MerchantId == merchantId && x.Status == Domain.Enums.PayoutStatus.Completed)
                .SumAsync(x => x.Amount);
    }
}