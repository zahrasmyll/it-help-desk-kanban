using HelpDesk.Web.Domain;

namespace HelpDesk.Tests;

public class WorkflowTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    private static Ticket Create() =>
        Ticket.Create("Wi-Fi", "No signal", "Network", Start);

    [Theory]
    [InlineData(-1, ResponseState.Pending, ResponseState.OnTime)]
    [InlineData(0, ResponseState.Pending, ResponseState.OnTime)]
    [InlineData(1, ResponseState.Overdue, ResponseState.Late)]
    public void FirstResponseUsesOriginalDeadline(int ticks, ResponseState waiting, ResponseState replied)
    {
        var ticket = Create();
        var now = Start.AddHours(24).AddTicks(ticks);
        Assert.Equal(waiting, ticket.ResponseAt(now));
        ticket.Change(TicketStatus.InProgress, TicketRole.Staff, now);
        Assert.Equal(now, ticket.FirstResponseUtc);
        Assert.Equal(replied, ticket.ResponseAt(now.AddDays(2)));
    }

    [Fact]
    public void StaffCanResolveAndClose()
    {
        var ticket = Create();
        ticket.Change(TicketStatus.InProgress, TicketRole.Staff, Start.AddHours(1));
        ticket.Change(TicketStatus.Resolved, TicketRole.Staff, Start.AddHours(2), "  Replaced cable  ");
        Assert.Equal("Replaced cable", ticket.Resolution);
        Assert.Equal(Start.AddHours(2), ticket.ResolvedUtc);
        ticket.Change(TicketStatus.Closed, TicketRole.Staff, Start.AddDays(1));
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Equal("Replaced cable", ticket.Resolution);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyResolutionDoesNotChangeTicket(string? reason)
    {
        var ticket = Create();
        ticket.Change(TicketStatus.InProgress, TicketRole.Staff, Start);
        var before = ticket.History.ToArray();
        Assert.Throws<InvalidOperationException>(() =>
            ticket.Change(TicketStatus.Resolved, TicketRole.Staff, Start, reason));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal(before, ticket.History);
    }

    [Fact]
    public void InvalidTransitionsAndWrongRolesAreRejected()
    {
        var ticket = Create();
        foreach (var status in new[] { TicketStatus.Open, TicketStatus.InProgress, TicketStatus.Resolved, TicketStatus.Closed })
        {
            Assert.Equal(status, ticket.Status);
            foreach (var role in Enum.GetValues<TicketRole>())
            foreach (var next in Enum.GetValues<TicketStatus>())
            {
                if ((status, role, next) is
                    (TicketStatus.Open, TicketRole.Staff, TicketStatus.InProgress) or
                    (TicketStatus.InProgress, TicketRole.Staff, TicketStatus.Resolved) or
                    (TicketStatus.Resolved, TicketRole.Staff, TicketStatus.Closed) or
                    (TicketStatus.Resolved, TicketRole.Requester, TicketStatus.Open))
                    continue;
                var before = ticket.History.ToArray();
                Assert.Throws<InvalidOperationException>(() => ticket.Change(next, role, Start, "Fix"));
                Assert.Equal(status, ticket.Status);
                Assert.Equal(before, ticket.History);
            }
            if (status == TicketStatus.Closed) break;
            var destination = status switch
            {
                TicketStatus.Open => TicketStatus.InProgress,
                TicketStatus.InProgress => TicketStatus.Resolved,
                _ => TicketStatus.Closed
            };
            ticket.Change(destination, TicketRole.Staff, Start, "Fix");
        }
    }
}
