using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Marketplace.Application.Interfaces.Repositories;

namespace Marketplace.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IMerchantRepository Merchants { get; }
        IProductRepository Products { get; }
        IOrderRepository Orders { get; }
        ITransactionRepository Transactions { get; }
        IMerchantPayoutRepository Payouts { get; }

        Task<int> SaveChangesAsync();
    }
}