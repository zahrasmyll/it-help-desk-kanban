using System;

namespace HelpDesk.Web.Domain;

public enum TicketStatus
{
    Open,
    Closed
}

public sealed class Ticket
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

    public string? AssignedStaff { get; private set; }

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
        AssignedStaff = staffName;
    }

    public static Ticket Create(
        string subject,
        string description,
        string category)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Subject is required.", nameof(subject));

        if (Array.IndexOf(AllowedCategories, category) < 0)
            throw new ArgumentException(
                "Category must be one of: Network, Account, Hardware, Software.",
                nameof(category));

        return new Ticket(subject, description, category);
    }
}