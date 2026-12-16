using Lab12.models;
using Microsoft.EntityFrameworkCore;

namespace Lab12.data;

public class AppDbContext : DbContext
{
    private string path;

    public DbSet<Researcher> Researchers => Set<Researcher>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Experiment> Experiments => Set<Experiment>();

    public AppDbContext(string path)
    {
        this.path = path;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite($"Data Source={path}");

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Experiment>().HasOne(item => item.Researcher).WithMany()
            .HasForeignKey(item => item.ResearcherId).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Experiment>().HasOne(item => item.Project).WithMany()
            .HasForeignKey(item => item.ProjectId).OnDelete(DeleteBehavior.Restrict);
    }
}
