using System;

namespace HelpDesk.Web.Domain;

public enum TicketStatus
{
    Open,
    Closed,
    InProgress,
    Resolved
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

    public Guid Id { get; private set; }
    public TicketStatus Status { get; private set; }

    public string Subject { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;

    private Ticket() { }

    private Ticket(string subject, string description, string category)
    {
        Id = Guid.NewGuid();
        Status = TicketStatus.Open;
        Subject = subject;
        Description = description;
        Category = category;
    }

    public static Ticket Create(
        string subject,
        string description,
        string category,
        DateTimeOffset? createdUtc = null)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Subject is required.", nameof(subject));

        if (Array.IndexOf(AllowedCategories, category) < 0)
            throw new ArgumentException(
                "Category must be one of: Network, Account, Hardware, Software.",
                nameof(category));

        var ticket = new Ticket(subject, description, category);
        var created = (createdUtc ?? DateTimeOffset.UtcNow).ToUniversalTime();
        ticket._history.Add(new TicketEvent(0, TicketStatus.Open, created, null));
        return ticket;
    }
}