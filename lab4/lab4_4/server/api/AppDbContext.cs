using lab4_4.Server.api.Models;
using Microsoft.EntityFrameworkCore;

namespace lab4_4.Server.api;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Medicine> Medicines => Set<Medicine>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<Rating> Ratings => Set<Rating>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.HasIndex(u => u.Login).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
        });
        b.Entity<Session>(e => e.HasIndex(s => s.Token).IsUnique());
        b.Entity<Category>(e => e.HasIndex(c => c.Name).IsUnique());
        b.Entity<Medicine>(e => e.HasIndex(m => m.Name).IsUnique());
        b.Entity<CartItem>(e => e.HasIndex(c => new { c.UserId, c.MedicineId }).IsUnique());
        b.Entity<Rating>(e => e.HasIndex(r => new { r.UserId, r.MedicineId }).IsUnique());
    }
}
