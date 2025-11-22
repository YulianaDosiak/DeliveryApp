public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }

    public override string ToString()
    {
        return $"ID: {Id}, Name: {Name}, Phone: {Phone ?? "N/A"}, Address: {Address ?? "N/A"}";
    }
}