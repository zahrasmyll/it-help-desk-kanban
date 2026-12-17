namespace HelpDesk.Web.Domain;

public enum TicketRole { Staff, Requester }
public enum ResponseState { Unknown, Pending, Overdue, OnTime, Late }

public sealed record TicketEvent(int Step, TicketStatus Status, DateTimeOffset AtUtc, string? Resolution);

public sealed partial class Ticket
{
    private readonly List<TicketEvent> _history = [];
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public IReadOnlyList<TicketEvent> History => _history.AsReadOnly();
    public DateTimeOffset? FirstResponseUtc => null;
    public DateTimeOffset? ResolvedUtc => null;
    public string? Resolution => null;

    public ResponseState ResponseAt(DateTimeOffset now) => ResponseState.Unknown;

    public void Change(TicketStatus next, TicketRole role, DateTimeOffset now, string? resolution = null)
    {
        throw new InvalidOperationException("No transitions defined yet.");
    }
}
