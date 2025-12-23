using Application.DTOs;
using Application.Interfaces;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public List<CustomerOrderDto> GetAllCustomersWithOrders()
        {
            return (from c in _context.Customers
                    join o in _context.Orders on c.Id equals o.CustomerId into co
                    from o in co.DefaultIfEmpty()
                    join p in _context.Products on o.ProductId equals p.Id into op
                    from p in op.DefaultIfEmpty()
                    select new CustomerOrderDto
                    {
                        Customer_Id = c.Id,
                        Customer_Name = c.Name,
                        Order_Id = o != null ? o.Id : null,
                        Amount = o != null ? o.Amount : null,
                        Product_Name = p != null ? p.Name : null,
                        Total_Cost = o != null ? o.Amount * p.Cost : null
                    }).ToList();
        }

        public void CreateCustomer(CreateCustomerDto dto)
        {
            var customer = new Customer
            {
                Id = dto.Id,
                Name = dto.Name,
                Address = dto.Address
            };

            _context.Customers.Add(customer);
            _context.SaveChanges();
        }
    }


}
