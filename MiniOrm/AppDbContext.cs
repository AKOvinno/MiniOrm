// Step 2 : Create the DbContext and register DbSets
public class AppDbContext : DbContext
{
    public AppDbContext(string connStr) : base(connStr) { }
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
}