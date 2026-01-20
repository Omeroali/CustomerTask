using Customers.Domain.Interfaces;
using Customers.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Customers.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;
        private readonly ICustomerRepository _customerRepository;

        public UnitOfWork(AppDbContext db, ICustomerRepository customerRepository)
        {
            _db = db;
            _customerRepository = customerRepository;
        }

        public ICustomerRepository Customers
        {
            get { return _customerRepository; }
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
