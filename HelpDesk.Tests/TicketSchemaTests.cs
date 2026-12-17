using HelpDesk.Web.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace HelpDesk.Tests;

public class TicketSchemaTests
{
    [Fact]
    public void FreshDatabase_HasAnOptionalStaffColumn()
    {
        using var database = new TicketTestDatabase();
        CheckStartup(database);
    }

    [Fact]
    public void ExistingDatabase_UpgradeAndRestartPreserveTicketAndAssignment()
    {
        using var database = new TicketTestDatabase();
        var id = Guid.NewGuid();
        using (var connection = database.OpenConnection())
        using (var command = connection.CreateCommand())
        {
            // HD-05 schema as stored before the assignment feature.
            command.CommandText = """
                CREATE TABLE Tickets (
                    Id TEXT NOT NULL PRIMARY KEY, Status TEXT NOT NULL,
                    Subject TEXT NOT NULL, Description TEXT NOT NULL, Category TEXT NOT NULL
                );
                INSERT INTO Tickets VALUES ($id, 'Open', 'Wi-Fi', 'No signal', 'Network');
                """;
            command.Parameters.AddWithValue("$id", id);
            command.ExecuteNonQuery();
        }

        CheckStartup(database);
        using (var upgraded = database.CreateContext())
        {
            var existing = Assert.Single(upgraded.Tickets);
            Assert.Null(existing.AssignedStaff);
            existing.AssignTo("Ada Kaya");
            upgraded.SaveChanges();
        }

        CheckStartup(database);

        using var db = database.CreateContext();
        var ticket = Assert.Single(db.Tickets);
        Assert.Equal(id, ticket.Id);
        Assert.Equal("Ada Kaya", ticket.AssignedStaff);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal("Wi-Fi", ticket.Subject);
        Assert.Equal("No signal", ticket.Description);
        Assert.Equal("Network", ticket.Category);
    }

    private static void CheckStartup(TicketTestDatabase database)
    {
        using var app = database.CreateApp();
        using var scope = app.Services.CreateScope();
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT count(*) FROM pragma_table_info('Tickets')
            WHERE name = 'AssignedStaff' AND "notnull" = 0
            """;
        Assert.Equal(1L, command.ExecuteScalar());
    }
}
