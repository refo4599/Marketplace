using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marketplace.Application.Interfaces.Repositories;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Enums;
using Marketplace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Order>> GetByCustomerAsync(Guid customerId)
            => await _dbSet
                .Include(x => x.Items)
                .ThenInclude(x => x.Product)
                .Where(x => x.CustomerId == customerId)
                .ToListAsync();

        public async Task<IEnumerable<Order>> GetByStatusAsync(OrderStatus status)
            => await _dbSet
                .Include(x => x.Customer)
                .Where(x => x.Status == status)
                .ToListAsync();

        public async Task<Order?> GetWithDetailsAsync(Guid orderId)
            => await _dbSet
                .Include(x => x.Items)
                .ThenInclude(x => x.Product)
                .Include(x => x.Customer)
                .Include(x => x.Transaction)
                .FirstOrDefaultAsync(x => x.Id == orderId);
    }
}