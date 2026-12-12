using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Admin.Categories;

[Authorize(Roles = "Administrator")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<TicketCategory> Categories { get; private set; } = [];

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        Categories = await _context.TicketCategory
            .OrderBy(category => category.Name)
            .ToListAsync();
    }

    // Categories are never deleted (tickets may use them). They are activated / deactivated.
    public async Task<IActionResult> OnPostToggleActiveAsync(int id)
    {
        var category = await _context.TicketCategory.FindAsync(id);
        if (category is null)
            return NotFound();

        category.IsActive = !category.IsActive;
        await _context.SaveChangesAsync();

        StatusMessage = category.IsActive
            ? $"\"{category.Name}\" is now active."
            : $"\"{category.Name}\" is now inactive and will not appear when creating tickets.";

        return RedirectToPage();
    }
}
