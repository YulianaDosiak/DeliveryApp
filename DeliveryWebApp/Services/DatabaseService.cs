using Npgsql;
using DeliveryWebApp.Models;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System;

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

        // #REGION: PRODUCTS
        public List<Product> GetAllProducts()
        {
            var list = new List<Product>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, name, price FROM products ORDER BY id", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2)
                });
            }
            return list;
        }

        public List<Product> GetProducts(string searchString, decimal? maxPrice, int pageIndex, int pageSize)
        {
            var list = new List<Product>();
            using var conn = GetConnection();
            conn.Open();

            var sql = @"SELECT id, name, price FROM products WHERE 1=1";

            if (!string.IsNullOrEmpty(searchString))
                sql += " AND LOWER(name) LIKE LOWER(@search)";

            if (maxPrice.HasValue)
                sql += " AND price <= @price";

            sql += " ORDER BY id DESC LIMIT @limit OFFSET @offset";

            using var cmd = new NpgsqlCommand(sql, conn);

            if (!string.IsNullOrEmpty(searchString))
                cmd.Parameters.AddWithValue("search", $"%{searchString}%");

            if (maxPrice.HasValue)
                cmd.Parameters.AddWithValue("price", maxPrice.Value);

            cmd.Parameters.AddWithValue("limit", pageSize);
            cmd.Parameters.AddWithValue("offset", (pageIndex - 1) * pageSize);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2)
                });
            }
            return list;
        }

        public int GetTotalProductsCount(string searchString)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "SELECT COUNT(*) FROM products WHERE LOWER(name) LIKE LOWER(@search)";
            using var cmd = new NpgsqlCommand(sql, conn);

            string searchPattern = string.IsNullOrEmpty(searchString) ? "%" : $"%{searchString}%";
            cmd.Parameters.AddWithValue("search", searchPattern);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void CreateProduct(Product product)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO products (name, price) VALUES (@name, @price)", conn);
            cmd.Parameters.AddWithValue("name", product.Name);
            cmd.Parameters.AddWithValue("price", product.Price);
            cmd.ExecuteNonQuery();
        }

        public void UpdateProduct(Product product)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE products SET name = @name, price = @price WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", product.Id);
            cmd.Parameters.AddWithValue("name", product.Name);
            cmd.Parameters.AddWithValue("price", product.Price);
            cmd.ExecuteNonQuery();
        }

        public void DeleteProduct(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM products WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        public Product? GetProductById(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, name, price FROM products WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Price = reader.GetDecimal(2)
                };
            }
            return null;
        }

        public bool ProductExists(string name)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM products WHERE LOWER(name) = LOWER(@name)", conn);
            cmd.Parameters.AddWithValue("name", name);
            return (long)cmd.ExecuteScalar()! > 0;
        }
        //CUSTOMERS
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

        public List<Customer> GetCustomers(string searchString, int pageIndex, int pageSize)
        {
            var list = new List<Customer>();
            using var conn = GetConnection();
            conn.Open();

            var sql = @"SELECT id, name, phone, address 
                        FROM customers 
                        WHERE LOWER(name) LIKE LOWER(@search) 
                        ORDER BY id DESC
                        LIMIT @limit OFFSET @offset";

            using var cmd = new NpgsqlCommand(sql, conn);
            string searchPattern = string.IsNullOrEmpty(searchString) ? "%" : $"%{searchString}%";

            cmd.Parameters.AddWithValue("search", searchPattern);
            cmd.Parameters.AddWithValue("limit", pageSize);
            cmd.Parameters.AddWithValue("offset", (pageIndex - 1) * pageSize);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Customer
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Address = reader.GetString(3)
                });
            }
            return list;
        }

        public int GetTotalCustomersCount(string searchString)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "SELECT COUNT(*) FROM customers WHERE LOWER(name) LIKE LOWER(@search)";
            using var cmd = new NpgsqlCommand(sql, conn);
            string searchPattern = string.IsNullOrEmpty(searchString) ? "%" : $"%{searchString}%";
            cmd.Parameters.AddWithValue("search", searchPattern);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void CreateCustomer(Customer c)
        {
            if (string.IsNullOrWhiteSpace(c.Name) || string.IsNullOrWhiteSpace(c.Phone) || string.IsNullOrWhiteSpace(c.Address))
            {
                throw new Exception("Error: All fields (Name, Phone, Address) are required!");
            }

            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO customers (name, phone, address) VALUES (@n, @p, @a)", conn);
            cmd.Parameters.AddWithValue("n", c.Name);
            cmd.Parameters.AddWithValue("p", c.Phone);
            cmd.Parameters.AddWithValue("a", c.Address);
            cmd.ExecuteNonQuery();
        }

        public void UpdateCustomer(Customer c)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "UPDATE customers SET name = @n, phone = @p, address = @a WHERE id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", c.Id);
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

        public Customer? GetCustomerById(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, name, phone, address FROM customers WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Customer
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Phone = reader.GetString(2),
                    Address = reader.GetString(3)
                };
            }
            return null;
        }

        public bool CustomerExists(string phone)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM customers WHERE phone = @phone", conn);
            cmd.Parameters.AddWithValue("phone", phone);
            return (long)cmd.ExecuteScalar()! > 0;
        }

        //ORDERS
        public List<Order> GetAllOrdersWithDetails()
        {
            var list = new List<Order>();
            using var conn = GetConnection();
            conn.Open();
            var sql = "SELECT order_id, order_date, order_status, customer_name, courier_name, total_amount FROM view_order_details ORDER BY order_date DESC";

            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Order
                {
                    Id = reader.GetInt32(0),
                    OrderDate = reader.GetDateTime(1),
                    Status = reader.GetString(2),
                    CustomerName = reader.GetString(3),
                    CourierName = reader.IsDBNull(4) ? "Not Assigned" : reader.GetString(4)
                });
            }
            return list;
        }

        public List<Order> GetOrdersWithDetails(int pageIndex, int pageSize)
        {
            var list = new List<Order>();
            using var conn = GetConnection();
            conn.Open();

            var sql = @"SELECT order_id, order_date, order_status, customer_name, courier_name, total_amount 
                        FROM view_order_details 
                        ORDER BY order_date DESC 
                        LIMIT @limit OFFSET @offset";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("limit", pageSize);
            cmd.Parameters.AddWithValue("offset", (pageIndex - 1) * pageSize);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Order
                {
                    Id = reader.GetInt32(0),
                    OrderDate = reader.GetDateTime(1),
                    Status = reader.GetString(2),
                    CustomerName = reader.GetString(3),
                    CourierName = reader.IsDBNull(4) ? "Not Assigned" : reader.GetString(4),
                    TotalAmount = reader.GetDecimal(5)
                });
            }
            return list;
        }

        public int GetTotalOrdersCount()
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "SELECT COUNT(*) FROM orders";
            using var cmd = new NpgsqlCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public Order? GetOrderById(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "SELECT order_id, order_date, order_status, customer_name, total_amount FROM view_order_details WHERE order_id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Order
                {
                    Id = reader.GetInt32(0),
                    OrderDate = reader.GetDateTime(1),
                    Status = reader.GetString(2),
                    CustomerName = reader.GetString(3),
                    TotalAmount = reader.GetDecimal(4)
                };
            }
            return null;
        }

        public void CreateOrder(Order o)
        {
            if (o.CustomerId <= 0)
                throw new Exception("Error: You must select a Customer!");

            if (string.IsNullOrEmpty(o.Status)) o.Status = "Pending";

            using var conn = GetConnection();
            conn.Open();

            var sql = "INSERT INTO orders (customer_id, courier_id, status, order_date) VALUES (@cid, @crid, @stat::order_status, CURRENT_TIMESTAMP)";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("cid", o.CustomerId);

            if (o.CourierId != null && o.CourierId > 0)
                cmd.Parameters.AddWithValue("crid", o.CourierId);
            else
                cmd.Parameters.AddWithValue("crid", DBNull.Value);

            cmd.Parameters.AddWithValue("stat", o.Status);
            cmd.ExecuteNonQuery();
        }

        public void UpdateOrder(Order o)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "UPDATE orders SET courier_id = @crid, status = @stat::order_status WHERE id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("id", o.Id);

            if (o.CourierId != null && o.CourierId > 0)
                cmd.Parameters.AddWithValue("crid", o.CourierId);
            else
                cmd.Parameters.AddWithValue("crid", DBNull.Value);

            cmd.Parameters.AddWithValue("stat", o.Status);
            cmd.ExecuteNonQuery();
        }

        public void DeleteOrder(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "DELETE FROM orders WHERE id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        public int GetLastOrderId()
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "SELECT MAX(id) FROM orders";
            using var cmd = new NpgsqlCommand(sql, conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool IsDuplicateOrder(int customerId)
        {
            using var conn = GetConnection();
            conn.Open();

            var sql = @"SELECT COUNT(*) FROM orders 
                        WHERE customer_id = @cid 
                        AND status = 'Pending'::order_status 
                        AND order_date::date = CURRENT_DATE";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("cid", customerId);

            long count = (long)cmd.ExecuteScalar()!;
            return count > 0;
        }

        public int GetCustomerOrderCount(int customerId)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM orders WHERE customer_id = @id", conn);
            cmd.Parameters.AddWithValue("id", customerId);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        //ORDER ITEMS
        public List<OrderDetailInfo> GetOrderItems(int orderId)
        {
            var list = new List<OrderDetailInfo>();
            using var conn = GetConnection();
            conn.Open();
            var sql = @"SELECT p.name, oi.quantity, p.price 
                        FROM orderitems oi
                        JOIN products p ON oi.product_id = p.id
                        WHERE oi.order_id = @id";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", orderId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new OrderDetailInfo
                {
                    ProductName = reader.GetString(0),
                    Quantity = reader.GetInt32(1),
                    UnitPrice = reader.GetDecimal(2)
                });
            }
            return list;
        }

        public void AddOrderItem(int orderId, int productId, int quantity)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "INSERT INTO orderitems (order_id, product_id, quantity) VALUES (@oid, @pid, @qty)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("oid", orderId);
            cmd.Parameters.AddWithValue("pid", productId);
            cmd.Parameters.AddWithValue("qty", quantity);
            cmd.ExecuteNonQuery();
        }

        public void DeleteOrderItem(int itemId)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "DELETE FROM orderitems WHERE id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", itemId);
            cmd.ExecuteNonQuery();
        }

        //COURIERS
        public List<Courier> GetAllCouriers()
        {
            var list = new List<Courier>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, name FROM couriers ORDER BY name", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Courier { Id = reader.GetInt32(0), Name = reader.GetString(1) });
            }
            return list;
        }

    }
}