using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace EC.NotificationService;

/// <summary>
/// Holds only the MassTransit inbox/outbox tables for this service.
/// They live in their own "notification" schema inside EC_POC_DB so they never clash with
/// the dbo.InboxState / dbo.OutboxMessage / dbo.OutboxState tables owned by EcDbContext.
/// </summary>
public class NotificationDbContext : DbContext
{
    public const string Schema = "notification";

    public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);   // must come before the Add...Entity calls

        modelBuilder.AddInboxStateEntity();      // dedupe: MessageId + ConsumerId
        modelBuilder.AddOutboxMessageEntity();   // required as a set, stays empty (we publish nothing)
        modelBuilder.AddOutboxStateEntity();

        base.OnModelCreating(modelBuilder);
    }
}
