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

        // #REGION: CUSTOMERS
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

        // #REGION: ORDERS
        public List<Order> GetAllOrdersWithDetails()
        {
            var list = new List<Order>();
            using var conn = GetConnection();
            conn.Open();
            var sql = "SELECT order_id, order_date, order_status, customer_name, customer_phone, courier_name, total_amount FROM view_order_details ORDER BY order_date DESC";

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
                    CourierName = reader.IsDBNull(5) ? "Not Assigned" : reader.GetString(5),
                    TotalAmount = reader.GetDecimal(6)
                });
            }
            return list;
        }

        public List<Order> GetOrdersWithDetails(int pageIndex, int pageSize)
        {
            var list = new List<Order>();
            using var conn = GetConnection();
            conn.Open();

            var sql = @"SELECT order_id, order_date, order_status, customer_name, customer_phone, courier_name, total_amount 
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
                    CourierName = reader.IsDBNull(5) ? "Not Assigned" : reader.GetString(5),
                    TotalAmount = reader.GetDecimal(6)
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

            var sql = "SELECT order_id, order_date, order_status, customer_name, courier_name, total_amount FROM view_order_details WHERE order_id = @id";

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
                    CourierName = reader.IsDBNull(4) ? "Not Assigned" : reader.GetString(4),
                    TotalAmount = reader.GetDecimal(5)
                };
            }
            return null;
        }

        public void CreateOrderWithTransaction(Order o, List<OrderItem> items)
        {
            if (o.CustomerId <= 0) throw new Exception("Error: You must select a Customer!");

            using var conn = GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                var sqlOrder = "INSERT INTO orders (customer_id, courier_id, status, order_date) VALUES (@cid, @crid, @stat::order_status, CURRENT_TIMESTAMP) RETURNING id";
                using var cmdOrder = new NpgsqlCommand(sqlOrder, conn, transaction);
                cmdOrder.Parameters.AddWithValue("cid", o.CustomerId);
                cmdOrder.Parameters.AddWithValue("crid", o.CourierId.HasValue && o.CourierId > 0 ? (object)o.CourierId.Value : DBNull.Value);
                cmdOrder.Parameters.AddWithValue("stat", o.Status ?? "Pending");

                int newOrderId = (int)cmdOrder.ExecuteScalar()!;

                foreach (var item in items)
                {
                    var sqlItem = "INSERT INTO orderitems (order_id, product_id, quantity) VALUES (@oid, @pid, @qty)";
                    using var cmdItem = new NpgsqlCommand(sqlItem, conn, transaction);
                    cmdItem.Parameters.AddWithValue("oid", newOrderId);
                    cmdItem.Parameters.AddWithValue("pid", item.ProductId);
                    cmdItem.Parameters.AddWithValue("qty", item.Quantity);
                    cmdItem.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }
        }

        public void CreateOrder(Order o)
        {
            if (o.CustomerId <= 0) throw new Exception("Error: You must select a Customer!");
            if (string.IsNullOrEmpty(o.Status)) o.Status = "Pending";

            using var conn = GetConnection();
            conn.Open();

            var sql = "INSERT INTO orders (customer_id, courier_id, status, order_date) VALUES (@cid, @crid, @stat::order_status, CURRENT_TIMESTAMP)";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("cid", o.CustomerId);
            cmd.Parameters.AddWithValue("crid", (o.CourierId != null && o.CourierId > 0) ? o.CourierId : DBNull.Value);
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
            cmd.Parameters.AddWithValue("crid", (o.CourierId != null && o.CourierId > 0) ? o.CourierId : DBNull.Value);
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

        // #REGION: ORDER ITEMS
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

        // #REGION: COURIERS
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

        // #REGION: WAREHOUSES
        public List<Warehouse> GetAllWarehouses()
        {
            var list = new List<Warehouse>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, name, address, phone FROM warehouses ORDER BY name", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Warehouse
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Address = reader.GetString(2),
                    Phone = reader.GetString(3)
                });
            }
            return list;
        }

        public Warehouse? GetWarehouseById(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, name, address, phone FROM warehouses WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Warehouse
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Address = reader.GetString(2),
                    Phone = reader.GetString(3)
                };
            }
            return null;
        }

        public void CreateWarehouse(Warehouse w)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO warehouses (name, address, phone) VALUES (@name, @address, @phone)", conn);
            cmd.Parameters.AddWithValue("name", w.Name);
            cmd.Parameters.AddWithValue("address", w.Address);
            cmd.Parameters.AddWithValue("phone", w.Phone);
            cmd.ExecuteNonQuery();
        }

        public void UpdateWarehouse(Warehouse w)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE warehouses SET name = @name, address = @address, phone = @phone WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", w.Id);
            cmd.Parameters.AddWithValue("name", w.Name);
            cmd.Parameters.AddWithValue("address", w.Address);
            cmd.Parameters.AddWithValue("phone", w.Phone);
            cmd.ExecuteNonQuery();
        }

        public void DeleteWarehouse(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM warehouses WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        public bool WarehouseExists(string name)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT COUNT(*) FROM warehouses WHERE LOWER(name) = LOWER(@name)", conn);
            cmd.Parameters.AddWithValue("name", name);
            return (long)cmd.ExecuteScalar()! > 0;
        }

        // #REGION: PAYMENTS
        public List<Payment> GetAllPayments()
        {
            var list = new List<Payment>();
            using var conn = GetConnection();
            conn.Open();
            var sql = "SELECT id, order_id, amount, method, status, payment_date FROM payments ORDER BY payment_date DESC";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Payment
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    Amount = reader.GetDecimal(2),
                    Method = reader.IsDBNull(3) ? "Cash" : reader.GetString(3),
                    Status = reader.GetString(4),
                    PaymentDate = reader.GetDateTime(5)
                });
            }
            return list;
        }

        public Payment? GetPaymentById(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, order_id, amount, method, status, payment_date FROM payments WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Payment
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    Amount = reader.GetDecimal(2),
                    Method = reader.GetString(3),
                    Status = reader.GetString(4),
                    PaymentDate = reader.GetDateTime(5)
                };
            }
            return null;
        }

        public Payment? GetPaymentByOrderId(int orderId)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "SELECT id, order_id, amount, method, status, payment_date FROM payments WHERE order_id = @oid";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("oid", orderId);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Payment
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    Amount = reader.GetDecimal(2),
                    Method = reader.IsDBNull(3) ? "Cash" : reader.GetString(3),
                    Status = reader.GetString(4),
                    PaymentDate = reader.GetDateTime(5)
                };
            }
            return null;
        }

        public void CreatePayment(Payment p)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "INSERT INTO payments (order_id, amount, method, status, payment_date) VALUES (@oid, @amt, @mth, @st, @dt)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("oid", p.OrderId);
            cmd.Parameters.AddWithValue("amt", p.Amount);
            cmd.Parameters.AddWithValue("mth", p.Method);
            cmd.Parameters.AddWithValue("st", p.Status);
            cmd.Parameters.AddWithValue("dt", p.PaymentDate);
            cmd.ExecuteNonQuery();
        }

        public void UpdatePayment(Payment p)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "UPDATE payments SET order_id = @oid, amount = @amt, method = @mth, status = @st, payment_date = @dt WHERE id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", p.Id);
            cmd.Parameters.AddWithValue("oid", p.OrderId);
            cmd.Parameters.AddWithValue("amt", p.Amount);
            cmd.Parameters.AddWithValue("mth", p.Method);
            cmd.Parameters.AddWithValue("st", p.Status);
            cmd.Parameters.AddWithValue("dt", p.PaymentDate);
            cmd.ExecuteNonQuery();
        }

        public void DeletePayment(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM payments WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }

        public void PayOrder(int orderId, string method)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "UPDATE payments SET status = 'Paid', method = @method, payment_date = CURRENT_TIMESTAMP WHERE order_id = @oid";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("oid", orderId);
            cmd.Parameters.AddWithValue("method", method);
            cmd.ExecuteNonQuery();
        }

        // #REGION: DELIVERIES
        public List<Delivery> GetAllDeliveries()
        {
            var list = new List<Delivery>();
            using var conn = GetConnection();
            conn.Open();
            var sql = "SELECT id, order_id, warehouse_id, courier_id, delivery_date, distance_km, status FROM deliveries ORDER BY delivery_date DESC";
            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Delivery
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    WarehouseId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    CourierId = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    DeliveryDate = reader.GetDateTime(4),
                    DistanceKm = reader.IsDBNull(5) ? 0 : reader.GetDecimal(5),
                    Status = reader.GetString(6)
                });
            }
            return list;
        }

        public Delivery? GetDeliveryById(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id, order_id, warehouse_id, courier_id, delivery_date, distance_km, status FROM deliveries WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Delivery
                {
                    Id = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    WarehouseId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                    CourierId = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    DeliveryDate = reader.GetDateTime(4),
                    DistanceKm = reader.IsDBNull(5) ? 0 : reader.GetDecimal(5),
                    Status = reader.GetString(6)
                };
            }
            return null;
        }

        public void CreateDelivery(Delivery d)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "INSERT INTO deliveries (order_id, warehouse_id, courier_id, delivery_date, status) VALUES (@oid, @wid, @cid, @date, @status)";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("oid", d.OrderId);
            cmd.Parameters.AddWithValue("wid", d.WarehouseId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("cid", d.CourierId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("date", d.DeliveryDate);
            cmd.Parameters.AddWithValue("status", d.Status);
            cmd.ExecuteNonQuery();
        }

        public void UpdateDelivery(Delivery d)
        {
            using var conn = GetConnection();
            conn.Open();
            var sql = "UPDATE deliveries SET order_id = @oid, warehouse_id = @wid, courier_id = @cid, delivery_date = @date, status = @status WHERE id = @id";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("id", d.Id);
            cmd.Parameters.AddWithValue("oid", d.OrderId);
            cmd.Parameters.AddWithValue("wid", d.WarehouseId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("cid", d.CourierId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("date", d.DeliveryDate);
            cmd.Parameters.AddWithValue("status", d.Status);
            cmd.ExecuteNonQuery();
        }

        public void DeleteDelivery(int id)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM deliveries WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("id", id);
            cmd.ExecuteNonQuery();
        }
    }
}