using HelpDesk.Web.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests;

// HD-11: priority survives a restart, and older databases are upgraded in place.
public class PriorityPersistenceTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(TicketPriority.High)]
    [InlineData(TicketPriority.Low)]
    public void FreshDatabase_StoresPriority(TicketPriority priority)
    {
        using var database = new TicketTestDatabase();
        StartApp(database);
        Guid id;
        using (var db = database.CreateContext())
        {
            var ticket = Ticket.Create("Server", "Down", "Network", Start, priority);
            db.Tickets.Add(ticket);
            db.SaveChanges();
            id = ticket.Id;
        }

        StartApp(database);

        using var reloaded = database.CreateContext();
        Assert.Equal(priority, reloaded.Tickets.Single(t => t.Id == id).Priority);
    }

    [Fact]
    public void ExistingDatabase_GetsMediumPriorityAndKeepsLaterChanges()
    {
        using var database = new TicketTestDatabase();
        var id = Guid.NewGuid();
        using (var connection = database.OpenConnection())
        using (var command = connection.CreateCommand())
        {
            // Schema as stored after HD-07 and HD-08, before priorities existed.
            command.CommandText = """
                CREATE TABLE Tickets (
                    Id TEXT NOT NULL PRIMARY KEY, Status TEXT NOT NULL,
                    Subject TEXT NOT NULL, Description TEXT NOT NULL, Category TEXT NOT NULL,
                    AssignedStaff TEXT NULL
                );
                INSERT INTO Tickets VALUES ($id, 'Open', 'Wi-Fi', 'No signal', 'Network', 'Ada Kaya');
                """;
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        StartApp(database);
        using (var upgraded = database.CreateContext())
        {
            var existing = Assert.Single(upgraded.Tickets);
            Assert.Equal(TicketPriority.Medium, existing.Priority);
            Assert.Equal("Ada Kaya", existing.AssignedStaff);
            existing.ChangePriority(TicketPriority.High, TicketRole.Staff);
            upgraded.SaveChanges();
        }

        StartApp(database);

        using var db = database.CreateContext();
        var ticket = Assert.Single(db.Tickets);
        Assert.Equal(id, ticket.Id);
        Assert.Equal(TicketPriority.High, ticket.Priority);
    }

    // HD-12 rollback: the previous release inserts tickets without a Priority value.
    [Fact]
    public void FreshDatabase_AcceptsTicketsWrittenByThePreviousRelease()
    {
        using var database = new TicketTestDatabase();
        StartApp(database);
        var id = Guid.NewGuid();
        using (var connection = database.OpenConnection())
        using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                INSERT INTO Tickets (Id, Status, Subject, Description, Category, AssignedStaff)
                VALUES ($id, 'Open', 'Wi-Fi', 'No signal', 'Network', NULL);
                """;
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        using var db = database.CreateContext();
        Assert.Equal(TicketPriority.Medium, db.Tickets.Single(t => t.Id == id).Priority);
    }

    private static void StartApp(TicketTestDatabase database)
    {
        using var app = database.CreateApp();
        using var scope = app.Services.CreateScope();
    }
}
