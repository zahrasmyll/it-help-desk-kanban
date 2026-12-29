using System;

namespace HelpDesk.Web.Domain;

public enum TicketStatus
{
    Open,
    Closed,
    InProgress,
    Resolved
}

public enum TicketPriority
{
    Low,
    Medium,
    High
}

public sealed partial class Ticket
{
    private static readonly string[] AllowedCategories =
    {
        "Network",
        "Account",
        "Hardware",
        "Software"
    };

    public static IReadOnlyList<string> Categories { get; } =
        Array.AsReadOnly(AllowedCategories);

    public Guid Id { get; private set; }
    public TicketStatus Status { get; private set; }

    public string Subject { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;

    public TicketPriority Priority { get; private set; } = TicketPriority.Medium;

    public string? AssignedStaff { get; private set; }
    public bool CanAssign => Status == TicketStatus.Open;

    private Ticket() { }

    private Ticket(string subject, string description, string category)
    {
        Id = Guid.NewGuid();
        Status = TicketStatus.Open;
        Subject = subject;
        Description = description;
        Category = category;
    }

    public void AssignTo(string? staffName)
    {
        if (!CanAssign)
            throw new InvalidOperationException("Only open tickets can be assigned.");

        if (string.IsNullOrWhiteSpace(staffName))
            throw new ArgumentException("Staff name is required.", nameof(staffName));

        AssignedStaff = staffName;
    }

    public static Ticket Create(
        string subject,
        string description,
        string category,
        DateTimeOffset? createdUtc = null,
        TicketPriority priority = TicketPriority.Medium)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Subject is required.", nameof(subject));

        if (Array.IndexOf(AllowedCategories, category) < 0)
            throw new ArgumentException(
                "Category must be one of: Network, Account, Hardware, Software.",
                nameof(category));

        if (!Enum.IsDefined(priority))
            throw new ArgumentException("Priority must be Low, Medium or High.", nameof(priority));

        var ticket = new Ticket(subject, description, category) { Priority = priority };
        var created = (createdUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
        ticket._history.Add(new TicketEvent(0, TicketStatus.Open, created, null));
        return ticket;
    }
}