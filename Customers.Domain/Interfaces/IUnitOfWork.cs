using System;
using System.Collections.Generic;
using System.Text;

namespace Customers.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        ICustomerRepository Customers { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
