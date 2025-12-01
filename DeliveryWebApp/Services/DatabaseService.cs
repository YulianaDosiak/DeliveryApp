using Npgsql;
using DeliveryWebApp.Models;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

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

        public bool ProductExists(string name)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM products WHERE LOWER(name) = LOWER(@name)", conn);
            cmd.Parameters.AddWithValue("name", name);

            long count = (long)cmd.ExecuteScalar()!;
            return count > 0;
        }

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

        public List<Customer> GetAllCustomers()
        {
            var list = new List<Customer>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, name, phone, address FROM customers ORDER BY name", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Customer
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Phone = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Address = reader.IsDBNull(3) ? "" : reader.GetString(3)
                });
            }
            return list;
        }

        public void CreateCustomer(Customer c)
        {
            if (string.IsNullOrWhiteSpace(c.Name) ||
                string.IsNullOrWhiteSpace(c.Phone) ||
                string.IsNullOrWhiteSpace(c.Address))
            {
                throw new Exception("Error: All fields (Name, Phone, Address) are required!");
            }

            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO customers (name, phone, address) VALUES (@n, @p, @a)", conn);

            //no DBNull.Value anymore
            cmd.Parameters.AddWithValue("n", c.Name);
            cmd.Parameters.AddWithValue("p", c.Phone);
            cmd.Parameters.AddWithValue("a", c.Address);

            cmd.ExecuteNonQuery();
        }

        public void DeleteCustomer(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM customers WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Courier> GetAllCouriers()
        {
            var list = new List<Courier>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, name FROM couriers ORDER BY name", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(new Courier { Id = reader.GetInt32(0), Name = reader.GetString(1) });
            return list;
        }

        public List<Order> GetAllOrdersWithDetails()
        {
            var list = new List<Order>();
            using var conn = GetConnection();
            conn.Open();
            string sql = @"
                SELECT o.id, o.order_date, o.status, c.name, cr.name 
                FROM orders o
                JOIN customers c ON o.customer_id = c.id
                LEFT JOIN couriers cr ON o.courier_id = cr.id
                ORDER BY o.order_date DESC";

            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Order
                {
                    Id = reader.GetInt32(0),
                    OrderDate = reader.GetDateTime(1),
                    Status = reader.GetString(2),
                    CustomerName = reader.GetString(3), // Ім'я замість ID
                    CourierName = reader.IsDBNull(4) ? "Not Assigned" : reader.GetString(4)
                });
            }
            return list;
        }

        public void CreateOrder(Order o)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO orders (customer_id, courier_id, status) VALUES (@cid, @crid, @stat)", conn);
            cmd.Parameters.AddWithValue("cid", o.CustomerId);
            cmd.Parameters.AddWithValue("crid", (object)o.CourierId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("stat", o.Status);
            cmd.ExecuteNonQuery();
        }

        public void DeleteOrder(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM orders WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }
    }
}