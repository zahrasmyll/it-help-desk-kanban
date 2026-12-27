namespace HelpDesk.Web.Domain;

public enum TicketRole { Staff, Requester }
public enum ResponseState { Unknown, Pending, Overdue, OnTime, Late }

public sealed record TicketEvent(int Step, TicketStatus Status, DateTimeOffset AtUtc, string? Resolution);

public sealed partial class Ticket
{
    public static readonly TimeSpan ResponseLimit = TimeSpan.FromHours(24);
    public static readonly TimeSpan ReopenWindow = TimeSpan.FromHours(48);
    public const int ReopenLimit = 2;

    public static TimeSpan ResponseLimitFor(TicketPriority priority) => priority switch
    {
        TicketPriority.High => TimeSpan.FromHours(4),
        TicketPriority.Low => TimeSpan.FromHours(72),
        _ => ResponseLimit
    };
    private readonly List<TicketEvent> _history = [];

    public IReadOnlyList<TicketEvent> History => _history.OrderBy(e => e.Step).ToArray();
    public DateTimeOffset? CreatedUtc => _history.SingleOrDefault(e => e.Step == 0)?.AtUtc;
    public DateTimeOffset? FirstResponseUtc =>
        History.FirstOrDefault(e => e.Status == TicketStatus.InProgress)?.AtUtc;
    public int ReopenCount => _history.Count(e => e.Step > 0 && e.Status == TicketStatus.Open);
    private TicketEvent? LastResolution => Status is TicketStatus.Resolved or TicketStatus.Closed
        ? History.LastOrDefault(e => e.Status == TicketStatus.Resolved) : null;
    public DateTimeOffset? ResolvedUtc => LastResolution?.AtUtc;
    public string? Resolution => LastResolution?.Resolution;

    public void ChangePriority(TicketPriority next, TicketRole role)
    {
        if (!Enum.IsDefined(next))
            throw new ArgumentException("Priority must be Low, Medium or High.", nameof(next));
        if (role != TicketRole.Staff)
            throw new InvalidOperationException("Only staff can change the priority.");
        if (Status is TicketStatus.Resolved or TicketStatus.Closed)
            throw new InvalidOperationException("The priority cannot change after the ticket is resolved.");
        Priority = next;
    }

    public DateTimeOffset? ResponseDueUtc => CreatedUtc + ResponseLimitFor(Priority);

    public bool IsEscalated(DateTimeOffset now) => ResponseAt(now) == ResponseState.Overdue;

    public static IReadOnlyList<Ticket> EscalationQueue(IEnumerable<Ticket> tickets, DateTimeOffset now) =>
        tickets.Where(t => t.IsEscalated(now))
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.ResponseDueUtc)
            .ToList();

    public ResponseState ResponseAt(DateTimeOffset now)
    {
        if (ResponseDueUtc is not { } deadline) return ResponseState.Unknown;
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
            case (TicketStatus.Resolved, TicketRole.Requester, TicketStatus.Open):
                if (ReopenCount >= ReopenLimit)
                    throw new InvalidOperationException("This ticket has already been reopened twice.");
                if (ResolvedUtc is not { } resolved || now - resolved > ReopenWindow)
                    throw new InvalidOperationException("The 48-hour reopening window has expired.");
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
