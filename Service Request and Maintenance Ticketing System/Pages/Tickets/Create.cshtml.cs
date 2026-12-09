using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service_Request_and_Maintenance_Ticketing_System.Dtos;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Tickets;

[Authorize]
public class CreateModel : PageModel
{
    [BindProperty]
    public CreateTicketDto Ticket { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!new[] { "Low", "Medium", "High", "Urgent" }.Contains(Ticket.Priority))
            ModelState.AddModelError(nameof(Ticket.Priority), "Select a valid priority.");

        if (Ticket.Attachment is not null && Ticket.Attachment.Length > 5 * 1024 * 1024)
            ModelState.AddModelError(nameof(Ticket.Attachment), "The attachment must be 5 MB or smaller.");

        if (!ModelState.IsValid)
            return Page();

        StatusMessage = "The ticket data passed validation.";
        return RedirectToPage();
    }
}
