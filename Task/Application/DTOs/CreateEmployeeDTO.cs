using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "Employee name is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 100 characters")]
        public string Name { get; set; }

        [Range(1000, 100000, ErrorMessage = "Salary must be between 1000 and 100000")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public int Department_Id { get; set; }
    }

}
