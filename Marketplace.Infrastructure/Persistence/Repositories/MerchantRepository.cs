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
    public class MerchantRepository : GenericRepository<Merchant>, IMerchantRepository
    {
        public MerchantRepository(AppDbContext context) : base(context) { }

        public async Task<Merchant?> GetByUserIdAsync(Guid userId)
            => await _dbSet.FirstOrDefaultAsync(x => x.UserId == userId);

        public async Task<Merchant?> GetWithProductsAsync(Guid merchantId)
            => await _dbSet
                .Include(x => x.Products)
                .FirstOrDefaultAsync(x => x.Id == merchantId);

        public async Task<IEnumerable<Merchant>> GetApprovedMerchantsAsync()
            => await _dbSet.Where(x => x.IsApproved).ToListAsync();
    }
}