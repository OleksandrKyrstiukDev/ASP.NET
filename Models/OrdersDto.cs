namespace Laboratory_4.Models;

public class OrderDto
{
    public Guid OrderId { get; set; }
    public string? CustomerName { get; set; }
    public DateTime OrderDate { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public Guid PizzaId { get; set; }
    public string? PizzaName { get; set; }
    public int Quantity { get; set; }
    public decimal Discount { get; set; }
    public decimal Price { get; set; }
}

public class CreateOrderDto
{
    public Guid CustomerId { get; set; }
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

public class CreateOrderItemDto
{
    public Guid PizzaId { get; set; }
    public int Quantity { get; set; }
    public decimal Discount { get; set; }
}

public class OrderListDto
{
    public Guid OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public string CustomerFullName { get; set; } = "";
    public int ItemsCount { get; set; }
}
