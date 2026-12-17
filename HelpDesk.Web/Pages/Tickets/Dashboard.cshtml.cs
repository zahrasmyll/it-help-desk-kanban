using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Mvc.RazorPages;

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

    public Task OnGetAsync()
    {
        return Task.CompletedTask;
    }
}
