using InventoryManagementDomain.Entitities;
using System.Collections.Generic;

namespace InventoryManagementDomain.Interfaces
{
    public interface IProductRepository
    {
        void Add(Product product);
        Product? GetById(int productId);
        IEnumerable<Product> GetAll();
        void Update(Product product);
        void Delete(int productId);
    }
}
