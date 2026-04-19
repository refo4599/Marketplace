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
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetByMerchantAsync(Guid merchantId)
            => await _dbSet
                .Include(x => x.Images)
                .Where(x => x.MerchantId == merchantId)
                .ToListAsync();

        public async Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId)
            => await _dbSet
                .Include(x => x.Images)
                .Where(x => x.CategoryId == categoryId)
                .ToListAsync();

        public async Task<Product?> GetWithDetailsAsync(Guid productId)
            => await _dbSet
                .Include(x => x.Images)
                .Include(x => x.Merchant)
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == productId);

        public async Task<IEnumerable<Product>> SearchAsync(string keyword)
            => await _dbSet
                .Include(x => x.Images)
                .Where(x => x.Name.Contains(keyword) || x.Description.Contains(keyword))
                .ToListAsync();
    }
}