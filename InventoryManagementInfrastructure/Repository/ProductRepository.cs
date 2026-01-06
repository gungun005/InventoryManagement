
using InventoryManagementDomain.Entitities;
using InventoryManagementDomain.Interfaces;
using InventoryManagementInfrastructure.Data;
using System.Collections.Generic;
using System.Data;

namespace InventoryManagementInfrastructure.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ProductRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<Product> GetAll()
        {
            var products = new List<Product>();

            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                "SELECT ProductId, Name, Category, Price, Quantity, CreatedDate FROM Products";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product(
                    reader.GetInt32(0),      // ProductId
                    reader.GetString(1),     // Name
                    reader.GetString(2),     // Category
                    reader.GetDecimal(3),    // Price
                    reader.GetInt32(4),      // Quantity
                    reader.GetDateTime(5)    // CreatedDate
                ));
            }

            return products;
        }

        public Product GetById(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                "SELECT ProductId, Name, Category, Price, Quantity, CreatedDate FROM Products WHERE ProductId=@Id";

            AddParam(command, "@Id", id);

            using var reader = command.ExecuteReader();
            if (!reader.Read()) return null;

            return new Product(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetDecimal(3),
                reader.GetInt32(4),
                reader.GetDateTime(5)
            );
        }

        public void Add(Product product)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                @"INSERT INTO Products (Name, Category, Price, Quantity, CreatedDate)
                  VALUES (@Name, @Category, @Price, @Qty, @CreatedDate)";

            AddParam(command, "@Name", product.Name);
            AddParam(command, "@Category", product.Category);
            AddParam(command, "@Price", product.Price);
            AddParam(command, "@Qty", product.Quantity);
            AddParam(command, "@CreatedDate", product.CreatedDate);

            command.ExecuteNonQuery();
        }

        public void Update(Product product)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText =
                @"UPDATE Products SET Name=@Name, Category=@Category, Price=@Price, Quantity=@Qty
                  WHERE ProductId=@Id";

            AddParam(command, "@Id", product.ProductId);
            AddParam(command, "@Name", product.Name);
            AddParam(command, "@Category", product.Category);
            AddParam(command, "@Price", product.Price);
            AddParam(command, "@Qty", product.Quantity);

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Products WHERE ProductId=@Id";

            AddParam(command, "@Id", id);
            command.ExecuteNonQuery();
        }

        private static void AddParam(IDbCommand command, string name, object value)
        {
            var param = command.CreateParameter();
            param.ParameterName = name;
            param.Value = value ?? DBNull.Value;
            command.Parameters.Add(param);
        }
    }
}
