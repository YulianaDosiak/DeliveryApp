using Npgsql;
using DeliveryWebApp.Models;
using System.Collections.Generic;

namespace DeliveryWebApp.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        private NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);

        // READ ALL
        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();
            using (var conn = GetConnection())
            {
                conn.Open();
                var sql = "SELECT id, name, price FROM products ORDER BY id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Price = reader.GetDecimal(2)
                            });
                        }
                    }
                }
            }
            return products;
        }

        // READ ONE
        public Product? GetProductById(int id)
        {
            Product? product = null;
            using (var conn = GetConnection())
            {
                conn.Open();
                var sql = "SELECT id, name, price FROM products WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            product = new Product
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Price = reader.GetDecimal(2)
                            };
                        }
                    }
                }
            }
            return product;
        }

        // CREATE
        public void CreateProduct(Product product)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var sql = "INSERT INTO products (name, price) VALUES (@name, @price)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("name", product.Name);
                    cmd.Parameters.AddWithValue("price", product.Price);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // UPDATE
        public void UpdateProduct(Product product)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var sql = "UPDATE products SET name = @name, price = @price WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", product.Id);
                    cmd.Parameters.AddWithValue("name", product.Name);
                    cmd.Parameters.AddWithValue("price", product.Price);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // DELETE
        public void DeleteProduct(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var sql = "DELETE FROM products WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}