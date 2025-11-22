using Npgsql;
using System.Collections.Generic;

public class DatabaseService
{
    private readonly string _connectionString = "Host=localhost;Username=postgres;Password=yuliana;Database=DeliveryDB";
    private NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }

    public void CreateCustomer(Customer customer)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            var sql = "INSERT INTO customers (name, phone, address) VALUES (@name, @phone, @address)";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("name", customer.Name);
                cmd.Parameters.AddWithValue("phone", (object)customer.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("address", (object)customer.Address ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public Customer? GetCustomerById(int id)
    {
        Customer? customer = null;
        using (var conn = GetConnection())
        {
            conn.Open();
            var sql = "SELECT id, name, phone, address FROM customers WHERE id = @id";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        customer = new Customer
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Phone = reader.IsDBNull(2) ? null : reader.GetString(2),
                            Address = reader.IsDBNull(3) ? null : reader.GetString(3)
                        };
                    }
                }
            }
        }
        return customer;
    }

    public List<Customer> GetAllCustomers()
    {
        var customers = new List<Customer>();
        using (var conn = GetConnection())
        {
            conn.Open();
            var sql = "SELECT id, name, phone, address FROM customers ORDER BY id";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(new Customer
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Phone = reader.IsDBNull(2) ? null : reader.GetString(2),
                            Address = reader.IsDBNull(3) ? null : reader.GetString(3)
                        });
                    }
                }
            }
        }
        return customers;
    }

    public void UpdateCustomer(Customer customer)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            var sql = "UPDATE customers SET name = @name, phone = @phone, address = @address WHERE id = @id";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("id", customer.Id);
                cmd.Parameters.AddWithValue("name", customer.Name);
                cmd.Parameters.AddWithValue("phone", (object)customer.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("address", (object)customer.Address ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public void DeleteCustomer(int id)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            var sql = "DELETE FROM customers WHERE id = @id";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public void CreateOrder(Order order)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            var sql = "INSERT INTO orders (customer_id, courier_id) VALUES (@customer_id, @courier_id)";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("customer_id", order.CustomerId);
                cmd.Parameters.AddWithValue("courier_id", (object)order.CourierId ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public List<Order> GetOrdersByCustomerId(int customerId)
    {
        var orders = new List<Order>();
        using (var conn = GetConnection())
        {
            conn.Open();
            var sql = "SELECT id, customer_id, courier_id, order_date, status FROM orders WHERE customer_id = @customer_id ORDER BY order_date DESC";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("customer_id", customerId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            Id = reader.GetInt32(0),
                            CustomerId = reader.GetInt32(1),
                            CourierId = reader.IsDBNull(2) ? null : reader.GetInt32(2),
                            OrderDate = reader.GetDateTime(3),
                            Status = reader.GetString(4)
                        });
                    }
                }
            }
        }
        return orders;
    }

    public void UpdateOrderStatus(int orderId, string newStatus)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            var sql = "UPDATE orders SET status = @status WHERE id = @id";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("id", orderId);
                cmd.Parameters.AddWithValue("status", newStatus);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public void DeleteOrder(int orderId)
    {
        using (var conn = GetConnection())
        {
            conn.Open();
            var sql = "DELETE FROM orders WHERE id = @id";
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("id", orderId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}