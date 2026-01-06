using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryManagementApplication.Interfaces
{
    public class ProductDTO
    {
       public int ProductId { get; set; }
        public string Name { get; set; } = null!;
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
