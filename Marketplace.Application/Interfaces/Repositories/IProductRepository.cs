using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Marketplace.Domain.Entities;

namespace Marketplace.Application.Interfaces.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetByMerchantAsync(Guid merchantId);
        Task<IEnumerable<Product>> GetByCategoryAsync(Guid categoryId);
        Task<Product?> GetWithDetailsAsync(Guid productId);
        Task<IEnumerable<Product>> SearchAsync(string keyword);
    }
}
