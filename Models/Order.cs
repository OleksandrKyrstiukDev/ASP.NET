namespace Laboratory_4.Models;


public class Order
{
    public Guid OrderId { get; set; }
    public Guid? CustomerId { get; set; }
    public DateTime OrderDate { get; set; }

    public Customer? Customer { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
