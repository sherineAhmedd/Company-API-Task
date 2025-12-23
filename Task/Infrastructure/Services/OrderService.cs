using Application.DTOs;
using Application.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public List<object> GetAllOrdersWithProducts()
        {
            return _context.Orders
                .Include(o => o.Product)
                .OrderByDescending(o => o.Id)
                .Select(o => new
                {
                    Order_Id = o.Id,
                    Product_Id = o.ProductId,
                    Product_Name = o.Product.Name
                })
                .Cast<object>()
                .ToList();
        }

        public void CreateOrder(CreateOrderDto dto)
        {
            var order = new Order
            {
                Id = dto.Id,
                CustomerId = dto.Customer_Id,
                ProductId = dto.Product_Id,
                Amount = dto.Amount
            };

            _context.Orders.Add(order);
            _context.SaveChanges();
        }
    }


}
