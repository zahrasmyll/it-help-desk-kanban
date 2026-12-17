using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Web.Pages.Tickets;

public class DashboardModel : PageModel
{
    private readonly HelpDeskDbContext _db;

    public DashboardModel(HelpDeskDbContext db)
    {
        _db = db;
    }

    public IReadOnlyDictionary<TicketStatus, int> StatusCounts { get; private set; } =
        new Dictionary<TicketStatus, int>();

    public IReadOnlyDictionary<string, int> CategoryCounts { get; private set; } =
        new Dictionary<string, int>();

    public IReadOnlyList<Ticket> Tickets { get; private set; } = new List<Ticket>();

    public TicketStatus? Status { get; set; }

    public string? Category { get; set; }

    public async Task OnGetAsync()
    {
        var tickets = await _db.Tickets
            .AsNoTracking()
            .ToListAsync();

        StatusCounts = Enum.GetValues<TicketStatus>()
            .ToDictionary(
                status => status,
                status => tickets.Count(ticket => ticket.Status == status));

        CategoryCounts = Ticket.Categories
            .ToDictionary(
                category => category,
                category => tickets.Count(ticket => ticket.Category == category));
    }
}
