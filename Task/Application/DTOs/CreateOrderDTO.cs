using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CreateOrderDto
    {
        [Required]
        [RegularExpression(@"^D-\d{2}$", ErrorMessage = "Order ID must be like D-01")]
        public string Id { get; set; }

        [Required]
        public string Customer_Id { get; set; }

        [Required]
        public int Product_Id { get; set; }

        [Range(1, 1000, ErrorMessage = "Amount must be at least 1")]
        public int Amount { get; set; }
    }

}
