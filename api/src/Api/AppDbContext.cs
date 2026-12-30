using Microsoft.EntityFrameworkCore;

public class Design
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int Price { get; set; }
    public int Minutes { get; set; }
    public required string[] Colors { get; set; }
}

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Design> Designs => Set<Design>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Design>().HasData(
            new Design { Id = 1, Title = "Cherry Chrome", Price = 799, Minutes = 60, Colors = ["#B8145F", "#FF7AB8"] },
            new Design { Id = 2, Title = "Lavender Aura", Price = 999, Minutes = 75, Colors = ["#6D3FD1", "#B9A1FF"] },
            new Design { Id = 3, Title = "Midnight French", Price = 699, Minutes = 45, Colors = ["#24141F", "#F8EEF6"] });
    }
}
