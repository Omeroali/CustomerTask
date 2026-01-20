using System;
using System.Collections.Generic;
using System.Text;
using Customers.Domain.Entities;


namespace Customers.Domain.Interfaces
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync(bool onlyActive = true);

        Task<Customer?> GetByIdAsync(int id);
        Task AddAsync(Customer customer);

        void Update(Customer customer);


        void Delete(Customer customer); 
    }
}
