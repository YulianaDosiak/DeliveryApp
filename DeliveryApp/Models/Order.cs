using System.Data;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int? CourierId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; }

    public override string ToString()
    {
        return $"ID: {Id}, (Customer ID: {CustomerId}), Status: {Status}, Date: {OrderDate.ToShortDateString()}, Courier ID: {CourierId?.ToString() ?? "Not assigned"}";
    }
}