using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Customers.Domain.Entities;
using Customers.Domain.Interfaces;
using Customers.Infrastructure.Data;


namespace Customers.Infrastructure.Repositories
{
    public class CustomerRepository(AppDbContext db) : ICustomerRepository
    {
        public async Task<List<Customer>> GetAllAsync(bool onlyActive = true)
        {
            var query = db.Customers.AsQueryable();
            if (!onlyActive)
                query = query.IgnoreQueryFilters();


            return await query.AsNoTracking().OrderByDescending(x => x.Id) .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await db.Customers.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(Customer customer)
        {

            await db.Customers.AddAsync(customer);
        }

        public void Update(Customer customer)
        {
            db.Customers.Update(customer);
        }

        public void Delete(Customer customer)
        {
            customer.IsActive = false;

            db.Customers.Update(customer);


        }














    }
}
