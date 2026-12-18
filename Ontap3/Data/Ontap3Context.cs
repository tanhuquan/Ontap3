using Microsoft.EntityFrameworkCore;

public class Ontap3Context(DbContextOptions<Ontap3Context> options) : DbContext(options)
{
    public DbSet<Ontap3.Models.Category> Category { get; set; } = default!;
    public DbSet<Ontap3.Models.Product> Product { get; set; } = default!;
}
