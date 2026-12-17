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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(ticket => ticket.Id);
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