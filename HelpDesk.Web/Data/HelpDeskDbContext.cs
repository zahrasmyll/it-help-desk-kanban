using HelpDesk.Web.Domain;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Web.Data;

public sealed class HelpDeskDbContext : DbContext
{
    public HelpDeskDbContext(DbContextOptions<HelpDeskDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets => Set<Ticket>();

    public void InitializeSchema()
    {
        if (Database.EnsureCreated())
            return;

        // EnsureCreated only initializes new databases. Keep tickets from HD-05/06.
        using var transaction = Database.BeginTransaction();
        var hasStaffColumn = Database.SqlQueryRaw<int>(
            "SELECT 1 AS Value FROM pragma_table_info('Tickets') WHERE name = 'AssignedStaff'")
            .Any();
        if (!hasStaffColumn)
            Database.ExecuteSqlRaw("ALTER TABLE Tickets ADD COLUMN AssignedStaff TEXT NULL");

        transaction.Commit();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(ticket => ticket.Id);
            // The database default lets the previous release insert tickets after a rollback.
            // The sentinel makes EF always send the value: Low is the enum's zero value and
            // would otherwise be treated as "not set" and replaced by the default.
            entity.Property(ticket => ticket.Priority)
                .HasConversion<string>()
                .HasDefaultValueSql("'Medium'")
                .HasSentinel((TicketPriority)(-1))
                .IsRequired();
            entity.Property(ticket => ticket.Status)
                .HasConversion<string>()
                .IsConcurrencyToken()
                .IsRequired();

            entity.Property(ticket => ticket.Subject)
                .IsRequired()
                .HasMaxLength(120);

            entity.Property(ticket => ticket.Description)
                .IsRequired()
                .HasMaxLength(2000);

            entity.Property(ticket => ticket.Category)
                .IsRequired()
                .HasMaxLength(80);

            entity.OwnsMany(t => t.History, events =>
            {
                events.ToTable("TicketEvents");
                events.WithOwner().HasForeignKey("TicketId");
                events.HasKey("TicketId", nameof(TicketEvent.Step));
                events.Property(e => e.Step).ValueGeneratedNever();
                events.Property(e => e.Status).HasConversion<string>();
            });
            entity.Navigation(t => t.History).UsePropertyAccessMode(PropertyAccessMode.Field);
        });
    }
}