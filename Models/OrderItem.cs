namespace Laboratory_4.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

public class OrderItem
{
    public Guid OrderId { get; set; }
    public Guid PizzaId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    [JsonIgnore]
    public Order? Order { get; set; }
    public Pizza? Pizza { get; set; }
    [NotMapped]
    public bool ToDelete { get; set; }
}