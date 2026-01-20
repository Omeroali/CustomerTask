using System;
using System.Collections.Generic;
using System.Text;
using Customers.Application.DTOs;




namespace Customers.Application.Services
{
    public interface ICustomerService
    {
        Task<List<CustomerResponseDto>> GetAllAsync(bool onlyActive = true);
        Task<CustomerResponseDto?> GetByIdAsync(int id);
        Task<CustomerResponseDto> CreateAsync(CustomerCreateDto dto);
        Task<bool> UpdateAsync(int id, CustomerUpdateDto dto);
        Task<bool> DeleteAsync(int id); 
    }
}
