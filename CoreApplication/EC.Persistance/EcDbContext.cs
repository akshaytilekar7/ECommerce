using EC.Domain;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace EC.Persistance;

public class EcDbContext : DbContext
{
    /// <summary>
    /// Generic DbContextOptions help with IOC configuration especially it create additional DbContext classes
    /// </summary>
    /// <param name="dbContextOptions"></param>
    public EcDbContext(DbContextOptions<EcDbContext> dbContextOptions) : base(dbContextOptions)
    {
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Case> Cases { get; set; }
    public DbSet<CaseType> CaseTypes { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EcDbContext).Assembly);

        // MassTransit EF Outbox/Inbox tables
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();

        modelBuilder.Entity<Case>(b =>
        {
            b.OwnsOne(c => c.Address, a =>
            {
                a.ToTable("CaseAddresses");
                a.WithOwner().HasForeignKey("CaseId");
                a.Property<int>("Id");   // technical DB key only
                a.HasKey("Id");

                a.Property(x => x.City).IsRequired().HasMaxLength(100);
            });
        });

        modelBuilder.Entity<Customer>(b =>
        {
            b.OwnsOne(c => c.Address, a =>
            {
                a.ToTable("CustomerAddresses");
                a.WithOwner().HasForeignKey("CustomerId");
                a.Property<int>("Id");   // technical DB key only
                a.HasKey("Id");

                a.Property(x => x.City).IsRequired().HasMaxLength(100);
            });
        });

        base.OnModelCreating(modelBuilder);
    }
}
