namespace InventoryManagementApplication.DTO
{
    public class UpdateProductDTO
    {
        public int ProductId { get; set; } // Needed for update
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}