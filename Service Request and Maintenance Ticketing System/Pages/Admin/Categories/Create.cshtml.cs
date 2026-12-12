using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Admin.Categories;

[Authorize(Roles = "Administrator")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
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
        public bool IsActive { get; set; } = true;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var name = Input.Name.Trim();

        // The name must be unique
        if (await _context.TicketCategory.AnyAsync(category => category.Name == name))
        {
            ModelState.AddModelError("Input.Name", "A category with this name already exists.");
            return Page();
        }

        _context.TicketCategory.Add(new TicketCategory
        {
            Name = name,
            Description = string.IsNullOrWhiteSpace(Input.Description) ? null : Input.Description.Trim(),
            IsActive = Input.IsActive
        });
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
