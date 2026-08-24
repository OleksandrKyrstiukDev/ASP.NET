namespace Laboratory_4.Data;
using Laboratory_4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DbPizzeria : DbContext
{
    public DbPizzeria(DbContextOptions<DbPizzeria> options) : base(options) { }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Pizza> Pizzas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PizzaConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new OrderConfiguration());
        modelBuilder.ApplyConfiguration(new OrderItemConfiguration());
        modelBuilder.Entity<Order>()
      .HasMany(o => o.OrderItems)
      .WithOne(oi => oi.Order)
      .HasForeignKey(oi => oi.OrderId)
      .OnDelete(DeleteBehavior.Cascade);
        base.OnModelCreating(modelBuilder);
    }
}

public class PizzaConfiguration : IEntityTypeConfiguration<Pizza>
{
    public void Configure(EntityTypeBuilder<Pizza> builder)
    {
        builder.ToTable("pizzas");

        builder.HasKey(p => p.PizzaId);
        builder.Property(p => p.PizzaId).HasColumnName("pizza_id").HasColumnType("binary(16)");
        builder.Property(p => p.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
        builder.Property(p => p.Description).HasColumnName("description").HasMaxLength(250);
        builder.Property(p => p.Price).HasColumnName("price").HasColumnType("decimal(10,2)");
        builder.Property(p => p.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
    }
}

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");

        builder.HasKey(c => c.CustomerId);
        builder.Property(c => c.CustomerId).HasColumnName("customer_id").HasColumnType("binary(16)");
        builder.Property(c => c.Surname).HasColumnName("surname").HasMaxLength(60);
        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(50);
        builder.Property(c => c.Patronymic).HasColumnName("patronymic").HasMaxLength(60);
        builder.Property(c => c.Phone).HasColumnName("phone").HasMaxLength(15);
        builder.Property(c => c.Address).HasColumnName("address").HasMaxLength(130);
    }
}

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.OrderId);
        builder.Property(o => o.OrderId).HasColumnName("order_id").HasColumnType("binary(16)");
        builder.Property(o => o.CustomerId).HasColumnName("customer_id").HasColumnType("binary(16)");
        builder.Property(o => o.OrderDate).HasColumnName("order_date").IsRequired();

        builder.HasOne(o => o.Customer).WithMany(c => c.Orders).HasForeignKey(o => o.CustomerId);
        builder.HasMany(o => o.OrderItems).WithOne(oi => oi.Order).HasForeignKey(oi => oi.OrderId);
    }
}

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_items");

        builder.HasKey(oi => new { oi.OrderId, oi.PizzaId });

        builder.Property(oi => oi.OrderId).HasColumnName("order_id_fk").HasColumnType("binary(16)");
        builder.Property(oi => oi.PizzaId).HasColumnName("pizza_id").HasColumnType("binary(16)");
        builder.Property(oi => oi.Quantity).HasColumnName("quantity").IsRequired();
        builder.Property(oi => oi.Price).HasColumnName("price").HasColumnType("decimal(10,2)");
        builder.Property(oi => oi.Discount).HasColumnName("discount").HasColumnType("decimal(5,2)");

        builder.HasOne(oi => oi.Order).WithMany(o => o.OrderItems).HasForeignKey(oi => oi.OrderId);
        builder.HasOne(oi => oi.Pizza).WithMany(p => p.OrderItems).HasForeignKey(oi => oi.PizzaId);
    }
}