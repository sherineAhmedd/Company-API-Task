using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class SalaryService : ISalaryService
    {
        private readonly AppDbContext _context;

        public SalaryService(AppDbContext context)
        {
            _context = context;
        }

        public List<object> GetSalarySumByDepartment()
        {
            return _context.Departments
                .GroupJoin(
                    _context.Employees,
                    d => d.Id,
                    e => e.DepartmentId,
                    (d, e) => new
                    {
                        Department_Id = d.Id,
                        Department_Name = d.Name,
                        Total_Salary = e.Sum(x => (decimal?)x.Salary) ?? 0
                    })
                .Cast<object>()
                .ToList();
        }
    }

}
