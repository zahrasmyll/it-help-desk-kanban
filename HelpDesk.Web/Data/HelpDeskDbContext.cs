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
        });
    }
}