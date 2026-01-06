using InventoryManagementApplication.DTO;
using System;
using System.Collections.Generic;
using System.Text;


namespace InventoryManagementApplication.Interfaces
{
    public interface IProductService
    {
        void AddProduct(AddProductDTO dto);
        void UpdateProduct(UpdateProductDTO dto);
        IEnumerable<ProductDTO> GetAllProducts();
        ProductDTO GetProductById(int id);
    }
}
