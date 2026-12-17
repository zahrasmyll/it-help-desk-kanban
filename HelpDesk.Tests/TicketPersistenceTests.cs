using System;
using System.Linq;
using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HelpDesk.Tests;

public class TicketPersistenceTests
{
    [Fact]
    public void CreatedTicket_CanBeSavedAndReloaded()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<HelpDeskDbContext>()
            .UseSqlite(connection)
            .Options;

        Guid ticketId;

        using (var db = new HelpDeskDbContext(options))
        {
            db.Database.EnsureCreated();

            var ticket = Ticket.Create(
                "Wi-Fi issue",
                "Cannot connect to Wi-Fi",
                "Network");

            ticketId = ticket.Id;
            db.Tickets.Add(ticket);
            db.SaveChanges();
        }

        using (var db = new HelpDeskDbContext(options))
        {
            var saved = db.Tickets.Single(ticket => ticket.Id == ticketId);

            Assert.Equal("Wi-Fi issue", saved.Subject);
            Assert.Equal("Cannot connect to Wi-Fi", saved.Description);
            Assert.Equal("Network", saved.Category);
            Assert.Equal(TicketStatus.Open, saved.Status);
        }
    }
}