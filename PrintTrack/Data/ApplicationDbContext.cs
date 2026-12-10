using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace PrintTrack.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Product>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(product => product.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Product>()
            .HasIndex(product => product.UserId);

        builder.Entity<Order>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(order => order.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Preserve products referenced by existing orders.
        builder.Entity<Order>()
            .HasOne(order => order.Product)
            .WithMany()
            .HasForeignKey(order => order.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasIndex(order => new { order.UserId, order.DueDate });
    }
}
