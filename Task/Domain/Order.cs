using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class Order
    {
        public string Id { get; set; }
        [Column("Customer_Id")]
        public string CustomerId { get; set; }
        [Column("Product_Id")]
        public int ProductId { get; set; }
        public int Amount { get; set; }

        public Customer Customer { get; set; }
        public Product Product { get; set; }
    }

}
