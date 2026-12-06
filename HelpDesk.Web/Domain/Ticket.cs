using System;

namespace HelpDesk.Web.Domain;

public enum TicketStatus
{
    Open,
    Closed
}

public sealed class Ticket
{
    public string Subject { get; }
    public string Description { get; }
    public string Category { get; }

    public Guid Id => Guid.Empty;
    public TicketStatus Status => TicketStatus.Closed;

    private Ticket(string subject, string description, string category)
    {
        Subject = subject;
        Description = description;
        Category = category;
    }

    public static Ticket Create(
        string subject,
        string description,
        string category)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Subject is required.", nameof(subject));

        return new Ticket(subject, description, category);
    }
}