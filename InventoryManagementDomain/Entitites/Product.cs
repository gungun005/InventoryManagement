namespace InventoryManagementDomain.Entitities
{
    public class Product
    {
        public int ProductId { get; private set; }
        public string Name { get; private set; } = "";
        public string Category { get; private set; } = "";
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }
        public DateTime CreatedDate { get; private set; }

        // Constructor for new product
        public Product(string name, string category, decimal price, int quantity)
        {
            Name = name;
            Category = category;
            Price = price;
            Quantity = quantity;
            CreatedDate = DateTime.Now;
        }

        // Constructor for reading from DB
        public Product(int productId, string name, string category, decimal price, int quantity, DateTime createdDate)
        {
            ProductId = productId;
            Name = name;
            Category = category;
            Price = price;
            Quantity = quantity;
            CreatedDate = createdDate;
        }

        public void UpdateName(string name) => Name = name;
        public void UpdateCategory(string category) => Category = category;
        public void UpdatePrice(decimal price) => Price = price;
        public void UpdateQuantity(int quantity) => Quantity = quantity;
    }
}
