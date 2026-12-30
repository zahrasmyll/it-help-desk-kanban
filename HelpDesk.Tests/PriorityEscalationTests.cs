using HelpDesk.Web.Domain;

namespace HelpDesk.Tests;

// HD-11: priority-based response deadlines and escalation.
public class PriorityEscalationTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    private static Ticket Create(TicketPriority priority) =>
        Ticket.Create("Wi-Fi", "No signal", "Network", Start, priority);

    // Replaces WorkflowTests.FirstResponseUsesOriginalDeadline: the single
    // 24-hour deadline now applies to Medium tickets only.
    [Theory]
    [InlineData(TicketPriority.High, 4, -1, ResponseState.Pending, ResponseState.OnTime)]
    [InlineData(TicketPriority.High, 4, 0, ResponseState.Pending, ResponseState.OnTime)]
    [InlineData(TicketPriority.High, 4, 1, ResponseState.Overdue, ResponseState.Late)]
    [InlineData(TicketPriority.Medium, 24, -1, ResponseState.Pending, ResponseState.OnTime)]
    [InlineData(TicketPriority.Medium, 24, 0, ResponseState.Pending, ResponseState.OnTime)]
    [InlineData(TicketPriority.Medium, 24, 1, ResponseState.Overdue, ResponseState.Late)]
    [InlineData(TicketPriority.Low, 72, -1, ResponseState.Pending, ResponseState.OnTime)]
    [InlineData(TicketPriority.Low, 72, 0, ResponseState.Pending, ResponseState.OnTime)]
    [InlineData(TicketPriority.Low, 72, 1, ResponseState.Overdue, ResponseState.Late)]
    public void FirstResponseDeadlineDependsOnPriority(
        TicketPriority priority, int hours, int ticks, ResponseState waiting, ResponseState replied)
    {
        var ticket = Create(priority);
        var now = Start.AddHours(hours).AddTicks(ticks);
        Assert.Equal(waiting, ticket.ResponseAt(now));
        ticket.Change(TicketStatus.InProgress, TicketRole.Staff, now);
        Assert.Equal(replied, ticket.ResponseAt(now.AddDays(5)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StaffCanChangePriorityBeforeResolution(bool started)
    {
        var ticket = Create(TicketPriority.Low);
        if (started)
            ticket.Change(TicketStatus.InProgress, TicketRole.Staff, Start.AddHours(1));

        ticket.ChangePriority(TicketPriority.High, TicketRole.Staff);

        Assert.Equal(TicketPriority.High, ticket.Priority);
    }

    [Fact]
    public void UndefinedPriorityIsRejectedOnChange()
    {
        var ticket = Create(TicketPriority.Low);

        Assert.Throws<ArgumentException>(() =>
            ticket.ChangePriority((TicketPriority)99, TicketRole.Staff));
        Assert.Equal(TicketPriority.Low, ticket.Priority);
    }

    [Fact]
    public void RequesterCannotChangePriority()
    {
        var ticket = Create(TicketPriority.Low);

        Assert.Throws<InvalidOperationException>(() =>
            ticket.ChangePriority(TicketPriority.High, TicketRole.Requester));
        Assert.Equal(TicketPriority.Low, ticket.Priority);
    }

    [Theory]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public void PriorityIsFixedAfterResolution(TicketStatus status)
    {
        var ticket = Create(TicketPriority.Low);
        ticket.Change(TicketStatus.InProgress, TicketRole.Staff, Start.AddHours(1));
        ticket.Change(TicketStatus.Resolved, TicketRole.Staff, Start.AddHours(2), "Restarted router");
        if (status == TicketStatus.Closed)
            ticket.Change(TicketStatus.Closed, TicketRole.Staff, Start.AddHours(3));

        Assert.Throws<InvalidOperationException>(() =>
            ticket.ChangePriority(TicketPriority.High, TicketRole.Staff));
        Assert.Equal(TicketPriority.Low, ticket.Priority);
    }

    [Theory]
    [InlineData(TicketPriority.High, 4, 0, false)]
    [InlineData(TicketPriority.High, 4, 1, true)]
    [InlineData(TicketPriority.Medium, 24, 1, true)]
    [InlineData(TicketPriority.Low, 24, 1, false)] // overdue under the old 24-hour rule
    [InlineData(TicketPriority.Low, 72, 1, true)]
    public void UnansweredTicketIsEscalatedAfterItsDeadline(
        TicketPriority priority, int hours, int ticks, bool escalated)
    {
        var ticket = Create(priority);
        Assert.Equal(escalated, ticket.IsEscalated(Start.AddHours(hours).AddTicks(ticks)));
    }

    [Fact]
    public void AnsweredTicketIsNotEscalatedEvenIfTheResponseWasLate()
    {
        var ticket = Create(TicketPriority.High);
        ticket.Change(TicketStatus.InProgress, TicketRole.Staff, Start.AddHours(5));

        Assert.Equal(ResponseState.Late, ticket.ResponseAt(Start.AddHours(6)));
        Assert.False(ticket.IsEscalated(Start.AddHours(6)));
    }

    [Fact]
    public void EscalationQueueListsHighPriorityFirstThenOldestDeadline()
    {
        var now = Start.AddHours(100);
        var lowOld = Ticket.Create("Printer", "Jam", "Hardware", Start, TicketPriority.Low);
        var mediumOld = Ticket.Create("Mail", "Bounce", "Software", Start, TicketPriority.Medium);
        var mediumNew = Ticket.Create("VPN", "Drops", "Network", Start.AddHours(70), TicketPriority.Medium);
        var highNew = Ticket.Create("Server", "Down", "Network", Start.AddHours(90), TicketPriority.High);
        var notDue = Ticket.Create("Laptop", "Slow", "Hardware", Start.AddHours(90), TicketPriority.Medium);
        var answered = Ticket.Create("Login", "Locked", "Account", Start, TicketPriority.High);
        answered.Change(TicketStatus.InProgress, TicketRole.Staff, Start.AddHours(1));

        var queue = Ticket.EscalationQueue([notDue, lowOld, mediumNew, answered, highNew, mediumOld], now);

        Assert.Equal([highNew, mediumOld, mediumNew, lowOld], queue);
    }

    [Fact]
    public void NewTicketsDefaultToMediumPriority()
    {
        var ticket = Ticket.Create("Wi-Fi", "No signal", "Network", Start);
        Assert.Equal(TicketPriority.Medium, ticket.Priority);
        Assert.Equal(TimeSpan.FromHours(24), Ticket.ResponseLimitFor(ticket.Priority));
    }
}
