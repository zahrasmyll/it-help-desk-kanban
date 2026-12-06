using System;

namespace HelpDesk.Web.Domain;

public sealed class Ticket
{
    private Ticket() { }

    public string Subject => "";
    public string Description => "";
    public string Category => "";

    public static Ticket Create(
        string subject,
        string description,
        string category)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new ArgumentException("Subject is required.", nameof(subject));

        return new Ticket();
    }
}