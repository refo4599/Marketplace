using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marketplace.Application.Interfaces;
using Marketplace.Application.Interfaces.Repositories;
using Marketplace.Infrastructure.Persistence.Repositories;

namespace Marketplace.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IUserRepository Users { get; }
        public IMerchantRepository Merchants { get; }
        public IProductRepository Products { get; }
        public IOrderRepository Orders { get; }
        public ITransactionRepository Transactions { get; }
        public IMerchantPayoutRepository Payouts { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Users = new UserRepository(context);
            Merchants = new MerchantRepository(context);
            Products = new ProductRepository(context);
            Orders = new OrderRepository(context);
            Transactions = new TransactionRepository(context);
            Payouts = new MerchantPayoutRepository(context);
        }

        public async Task<int> SaveChangesAsync()
            => await _context.SaveChangesAsync();

        public void Dispose()
            => _context.Dispose();
    }
}