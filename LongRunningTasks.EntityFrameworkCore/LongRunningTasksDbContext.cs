using LongRunningTasks.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace LongRunningTasks.EntityFrameworkCore;

public class LongRunningTasksDbContext : AbpDbContext<LongRunningTasksDbContext>
{
    public LongRunningTasksDbContext(DbContextOptions<LongRunningTasksDbContext> options) : base(options)
    {
    }

    public DbSet<Calculus> Calculus => Set<Calculus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Calculus>(b => {
            b.HasKey(c => c.Id);
            b.Property(c => c.Target).IsRequired();

            b.OwnsMany(c => c.Steps, s =>
            {
                s.WithOwner().HasForeignKey("CalculusId");
                s.Property(s => s.CompletedAt).IsRequired();
                s.Property(s => s.Digit).IsRequired();
            });

            //b.ConfigureByConvention(); // Dar uma olhada nisso aqui depois
        });

        //Always call the base method
        base.OnModelCreating(modelBuilder);
    }
}
