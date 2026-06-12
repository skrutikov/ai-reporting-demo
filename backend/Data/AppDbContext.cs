using AiReportingBackend.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AiReportingBackend.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(customer => customer.CustomerId);

            entity.Property(customer => customer.CustomerId)
                .HasColumnName("CustomerID");
        });
    }
}
