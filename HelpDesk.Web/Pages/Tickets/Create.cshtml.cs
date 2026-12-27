using System.ComponentModel.DataAnnotations;
using HelpDesk.Web.Data;
using HelpDesk.Web.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HelpDesk.Web.Pages.Tickets;

public class CreateModel : PageModel
{
    private readonly HelpDeskDbContext _db;

    public CreateModel(HelpDeskDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public TicketForm Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        Ticket ticket;

        try
        {
            ticket = Ticket.Create(
                Input.Subject,
                Input.Description,
                Input.Category,
                priority: Input.Priority);
        }
        catch (ArgumentException ex) when (ex.ParamName == "subject")
        {
            ModelState.AddModelError("Input.Subject", ex.Message);
            return Page();
        }
        catch (ArgumentException ex) when (ex.ParamName == "category")
        {
            ModelState.AddModelError("Input.Category", ex.Message);
            return Page();
        }
        catch (ArgumentException ex) when (ex.ParamName == "priority")
        {
            ModelState.AddModelError("Input.Priority", ex.Message);
            return Page();
        }

        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();

        return RedirectToPage("./Details", new { id = ticket.Id });
    }

    public class TicketForm
    {
        [Required, StringLength(120)]
        public string Subject { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Category { get; set; } = string.Empty;

        public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    }
}