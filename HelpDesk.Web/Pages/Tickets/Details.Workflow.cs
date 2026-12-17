using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Web.Pages.Tickets;

public partial class DetailsModel
{
    public Task<IActionResult> OnPostChangeAsync(
        [FromRoute] Guid id, TicketStatus? next, TicketRole? role, int? version, string? resolution)
        => OnGetAsync(id);
}
