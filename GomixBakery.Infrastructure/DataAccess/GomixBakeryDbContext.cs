using GomixBakery.Domain.Entities;
using GomixBakery.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace GomixBakery.Infrastructure.DataAccess;

public class GomixBakeryDbContext(DbContextOptions<GomixBakeryDbContext> options) : DbContext(options)
{
    public DbSet<Bread> Breads => Set<Bread>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Status> Statuses => Set<Status>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new())
    {
        foreach (var entry in base.ChangeTracker.Entries<BaseEntity>()
                     .Where(q => q.State is EntityState.Added or EntityState.Modified))
        {
            entry.Entity.DateModified = DateTime.Now;

            if (entry.State == EntityState.Added)
            {
                entry.Entity.IsAvailable = true;
                entry.Entity.DateCreated = DateTime.Now;
            }
        }
        
        return base.SaveChangesAsync(cancellationToken);
    }
}