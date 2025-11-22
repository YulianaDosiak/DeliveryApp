using System;

class Program
{
    private static readonly DatabaseService dbService = new DatabaseService();

    static void Main(string[] args)
    {
        Console.WriteLine("--- Console Order Manager ---");

        try
        {
            var customers = dbService.GetAllCustomers();
            Console.WriteLine($"Successfully connected to DB. Loaded {customers.Count} customers.");
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("DATABASE CONNECTION ERROR!");
            Console.WriteLine("Please check your ConnectionString in DatabaseService.cs");
            Console.WriteLine($"Details: {ex.Message}");
            Console.ResetColor();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            return;
        }

        bool running = true;
        while (running)
        {
            Console.WriteLine("\n--- Main Menu ---");
            Console.WriteLine("1. Manage Customers");
            Console.WriteLine("2. Manage Orders");
            Console.WriteLine("3. Exit");
            Console.Write("Your choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    ManageCustomers();
                    break;
                case "2":
                    ManageOrders();
                    break;
                case "3":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }

        Console.WriteLine("Exiting application.");
    }

    private static void ManageCustomers()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine("\n--- Customer Menu ---");
            Console.WriteLine("1. Create new customer");
            Console.WriteLine("2. Show all customers");
            Console.WriteLine("3. Update customer details");
            Console.WriteLine("4. Delete customer (and all related orders!)");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Your choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    CreateCustomer();
                    break;
                case "2":
                    ListAllCustomers();
                    break;
                case "3":
                    UpdateCustomer();
                    break;
                case "4":
                    DeleteCustomer();
                    break;
                case "5":
                    back = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    private static void ManageOrders()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine("\n--- Order Menu ---");
            Console.WriteLine("1. Create new order");
            Console.WriteLine("2. Show all orders for a customer");
            Console.WriteLine("3. Update order status");
            Console.WriteLine("4. Delete order");
            Console.WriteLine("5. Back to Main Menu");
            Console.Write("Your choice: ");

            switch (Console.ReadLine())
            {
                case "1":
                    CreateOrder();
                    break;
                case "2":
                    ListOrdersForCustomer();
                    break;
                case "3":
                    UpdateOrderStatus();
                    break;
                case "4":
                    DeleteOrder();
                    break;
                case "5":
                    back = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    private static void CreateCustomer()
    {
        Console.WriteLine("\n> Creating new customer");
        Console.Write("Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Phone: ");
        string? phone = Console.ReadLine();
        Console.Write("Address: ");
        string? address = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Error: Name cannot be empty.");
            return;
        }

        var customer = new Customer { Name = name, Phone = phone, Address = address };
        dbService.CreateCustomer(customer);
        Console.WriteLine("Successfully created!");
    }

    private static void ListAllCustomers()
    {
        Console.WriteLine("\n> List of all customers");
        var customers = dbService.GetAllCustomers();
        if (customers.Count == 0)
        {
            Console.WriteLine("No customers found.");
            return;
        }

        foreach (var c in customers)
        {
            Console.WriteLine(c);
        }
    }

    private static void UpdateCustomer()
    {
        Console.Write("\n> Enter customer ID to update: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var customer = dbService.GetCustomerById(id);
        if (customer == null)
        {
            Console.WriteLine("Customer with this ID not found.");
            return;
        }

        Console.WriteLine($"Current data: {customer}");
        Console.Write($"New name (current: {customer.Name}): ");
        customer.Name = Console.ReadLine() ?? customer.Name;
        Console.Write($"New phone (current: {customer.Phone}): ");
        customer.Phone = Console.ReadLine() ?? customer.Phone;
        Console.Write($"New address (current: {customer.Address}): ");
        customer.Address = Console.ReadLine() ?? customer.Address;

        dbService.UpdateCustomer(customer);
        Console.WriteLine("Successfully updated!");
    }

    private static void DeleteCustomer()
    {
        Console.Write("\n> Enter customer ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"WARNING! Are you sure you want to delete customer with ID={id}?");
        Console.WriteLine("This will also delete ALL related orders (ON DELETE CASCADE).");
        Console.Write("Enter 'yes' to confirm: ");
        Console.ResetColor();

        if (Console.ReadLine()?.ToLower() == "yes")
        {
            dbService.DeleteCustomer(id);
            Console.WriteLine("Customer (and their orders) deleted.");
        }
        else
        {
            Console.WriteLine("Deletion canceled.");
        }
    }

    private static void CreateOrder()
    {
        Console.WriteLine("\n> Creating new order");
        Console.Write("Enter Customer ID: ");
        if (!int.TryParse(Console.ReadLine(), out int customerId))
        {
            Console.WriteLine("Invalid Customer ID.");
            return;
        }

        if (dbService.GetCustomerById(customerId) == null)
        {
            Console.WriteLine("Error: Customer with this ID does not exist.");
            return;
        }

        Console.Write("Enter Courier ID (or press Enter to skip): ");
        int? courierId = null;
        if (int.TryParse(Console.ReadLine(), out int cId))
        {
            courierId = cId;
        }

        var order = new Order { CustomerId = customerId, CourierId = courierId };
        dbService.CreateOrder(order);
        Console.WriteLine("Order successfully created (status 'Pending', date - current).");
    }

    private static void ListOrdersForCustomer()
    {
        Console.Write("\n> Enter Customer ID to view their orders: ");
        if (!int.TryParse(Console.ReadLine(), out int customerId))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var customer = dbService.GetCustomerById(customerId);
        if (customer == null)
        {
            Console.WriteLine("Customer with this ID not found.");
            return;
        }

        Console.WriteLine($"\n> Orders for customer: {customer.Name} (ID: {customer.Id})");
        var orders = dbService.GetOrdersByCustomerId(customerId);
        if (orders.Count == 0)
        {
            Console.WriteLine("This customer has no orders yet.");
            return;
        }

        foreach (var o in orders)
        {
            Console.WriteLine(o);
        }
    }

    private static void UpdateOrderStatus()
    {
        Console.Write("\n> Enter Order ID to update status: ");
        if (!int.TryParse(Console.ReadLine(), out int orderId))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Console.Write("Enter new status (e.g., 'Preparing', 'In transit', 'Delivered'): ");
        string? newStatus = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(newStatus))
        {
            Console.WriteLine("Status cannot be empty.");
            return;
        }

        dbService.UpdateOrderStatus(orderId, newStatus);
        Console.WriteLine("Order status successfully updated!");
    }

    private static void DeleteOrder()
    {
        Console.Write("\n> Enter Order ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int orderId))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Console.Write($"Are you sure you want to delete order {orderId}? (yes/no): ");
        if (Console.ReadLine()?.ToLower() == "yes")
        {
            dbService.DeleteOrder(orderId);
            Console.WriteLine("Order deleted.");
        }
        else
        {
            Console.WriteLine("Deletion canceled.");
        }
    }
}