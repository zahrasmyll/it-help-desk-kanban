using HelpDesk.Web.Domain;

namespace HelpDesk.Tests;

public class TicketAssignmentTests
{
    [Fact]
    public void AssignTo_OpenTicket_KeepsStatusAndStoresName()
    {
        var ticket = Ticket.Create("Wi-Fi", "No signal", "Network");
        ticket.AssignTo("Ada Kaya");

        Assert.Equal("Ada Kaya", ticket.AssignedStaff);
        Assert.Equal(TicketStatus.Open, ticket.Status);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void AssignTo_BlankName_PreservesExistingAssignment(string? name)
    {
        var ticket = Ticket.Create("Wi-Fi", "No signal", "Network");
        ticket.AssignTo("Ece Demir");

        Assert.Throws<ArgumentException>("staffName", () => ticket.AssignTo(name));
        Assert.Equal("Ece Demir", ticket.AssignedStaff);
    }
}
