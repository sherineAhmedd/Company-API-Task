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
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public List<EmployeeDto> GetAllEmployees()
        {
            return _context.Employees
                .Include(e => e.Department)
                .Select(e => new EmployeeDto
                {
                    Employee_Id = e.Id,
                    Employee_Name = e.Name,
                    Department_Name = e.Department.Name
                })
                .ToList();
        }

        public void CreateEmployee(CreateEmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Salary = dto.Salary,
                DepartmentId = dto.Department_Id
            };

            _context.Employees.Add(employee);
            _context.SaveChanges();
        }
    }


}
