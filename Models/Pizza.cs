namespace Laboratory_4.Models;
using System.Text.Json.Serialization;

public class Pizza
{
    public Guid PizzaId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsDeleted { get; set; } = false;

    [JsonIgnore]
    public ICollection<OrderItem>? OrderItems { get; set; }
}
