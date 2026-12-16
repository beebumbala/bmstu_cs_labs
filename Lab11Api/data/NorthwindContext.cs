using Lab11Api.models;
using Microsoft.EntityFrameworkCore;

namespace Lab11Api.data;

public class NorthwindContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();

    public NorthwindContext(DbContextOptions<NorthwindContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Category>().ToTable("categories");
        model.Entity<Category>().Property(item => item.Id).HasColumnName("category_id");
        model.Entity<Category>().Property(item => item.Name).HasColumnName("category_name").HasMaxLength(15);
        model.Entity<Category>().Property(item => item.Description).HasColumnName("description");
    }
}
