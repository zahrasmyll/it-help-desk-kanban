namespace HelpDesk.Web.Domain;

public sealed class Ticket
{
    private Ticket() { }

    public static Ticket Create(
        string subject,
        string description,
        string category)
    {
        return new Ticket();
    }
}