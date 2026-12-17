namespace HelpDesk.Web.Domain;

public enum TicketRole { Staff, Requester }
public enum ResponseState { Unknown, Pending, Overdue, OnTime, Late }

public sealed record TicketEvent(int Step, TicketStatus Status, DateTimeOffset AtUtc, string? Resolution);

public sealed partial class Ticket
{
    public static readonly TimeSpan ResponseLimit = TimeSpan.FromHours(24);
    private readonly List<TicketEvent> _history = [];

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public IReadOnlyList<TicketEvent> History => _history.OrderBy(e => e.Step).ToArray();
    public DateTimeOffset? CreatedUtc => _history.SingleOrDefault(e => e.Step == 0)?.AtUtc;
    public DateTimeOffset? FirstResponseUtc =>
        History.FirstOrDefault(e => e.Status == TicketStatus.InProgress)?.AtUtc;
    private TicketEvent? LastResolution =>
        History.LastOrDefault(e => e.Status == TicketStatus.Resolved);
    public DateTimeOffset? ResolvedUtc => LastResolution?.AtUtc;
    public string? Resolution => LastResolution?.Resolution;

    public ResponseState ResponseAt(DateTimeOffset now)
    {
        if (CreatedUtc is not { } created) return ResponseState.Unknown;
        var deadline = created + ResponseLimit;
        if (FirstResponseUtc is { } first)
            return first <= deadline ? ResponseState.OnTime : ResponseState.Late;
        return now <= deadline ? ResponseState.Pending : ResponseState.Overdue;
    }

    public void Change(TicketStatus next, TicketRole role, DateTimeOffset now, string? resolution = null)
    {
        if (History.LastOrDefault() is { } last && now < last.AtUtc)
            throw new InvalidOperationException("The time is earlier than the last change.");

        switch (Status, role, next)
        {
            case (TicketStatus.Open, TicketRole.Staff, TicketStatus.InProgress):
            case (TicketStatus.Resolved, TicketRole.Staff, TicketStatus.Closed):
                break;
            case (TicketStatus.InProgress, TicketRole.Staff, TicketStatus.Resolved):
                if (string.IsNullOrWhiteSpace(resolution))
                    throw new InvalidOperationException("Explain how the issue was resolved.");
                break;
            default:
                throw new InvalidOperationException("This change is not allowed for the current status and role.");
        }

        int step = (_history.Max(e => (int?)e.Step) ?? 0) + 1;
        _history.Add(new TicketEvent(step, next, now.ToUniversalTime(),
            next == TicketStatus.Resolved ? resolution!.Trim() : null));
        Status = next;
    }
}
