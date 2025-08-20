using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Models;

namespace RestaurantMenu.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<MenuCategory> Categories => Set<MenuCategory>();
    public DbSet<MenuItem> Items => Set<MenuItem>();
    public DbSet<MenuItemImage> ItemImages => Set<MenuItemImage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<MenuCategory>()
            .HasMany(c => c.Children)
            .WithOne(c => c.Parent)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<MenuCategory>()
            .HasMany(c => c.Items)
            .WithOne(i => i.Category)
            .HasForeignKey(i => i.CategoryId);

        builder.Entity<MenuItem>()
            .HasMany(i => i.Images)
            .WithOne(im => im.MenuItem!)
            .HasForeignKey(im => im.MenuItemId);

        builder.Entity<MenuCategory>().HasQueryFilter(c => !c.IsHidden);
        // No filtro global de MenuItem para permitir elegir (se puede ocultar en consulta)
    }
}
