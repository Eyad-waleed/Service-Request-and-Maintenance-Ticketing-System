using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Admin.Categories;

[Authorize(Roles = "Administrator")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var category = await _context.TicketCategory.FindAsync(id);
        if (category is null)
            return NotFound();

        Input = new InputModel
        {
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var category = await _context.TicketCategory.FindAsync(id);
        if (category is null)
            return NotFound();

        if (!ModelState.IsValid)
            return Page();

        var name = Input.Name.Trim();

        // The name must stay unique (ignore this category itself)
        if (await _context.TicketCategory.AnyAsync(item => item.Name == name && item.Id != id))
        {
            ModelState.AddModelError("Input.Name", "A category with this name already exists.");
            return Page();
        }

        category.Name = name;
        category.Description = string.IsNullOrWhiteSpace(Input.Description) ? null : Input.Description.Trim();
        category.IsActive = Input.IsActive;
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
