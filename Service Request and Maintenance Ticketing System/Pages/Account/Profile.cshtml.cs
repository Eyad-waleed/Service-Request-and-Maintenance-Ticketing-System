using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Account;

[Authorize]
public class ProfileModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public ProfileModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // Read-only display properties
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? CurrentPhoneNumber { get; set; }
    public string CurrentFullName { get; set; } = string.Empty;
    public string? CurrentDepartment { get; set; }
    public string RoleName { get; set; } = string.Empty;

    [TempData]
    public string? StatusMessage { get; set; }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [StringLength(100)]
        [Display(Name = "Department / Building")]
        public string? Department { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return RedirectToPage("/Account/Login");

        await LoadDisplayDataAsync(user);

        Input = new InputModel
        {
            FullName = user.FullName,
            PhoneNumber = user.PhoneNumber,
            Department = user.Department
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return RedirectToPage("/Account/Login");

        if (!ModelState.IsValid)
        {
            await LoadDisplayDataAsync(user);
            return Page();
        }

        user.FullName = Input.FullName.Trim();
        user.PhoneNumber = string.IsNullOrWhiteSpace(Input.PhoneNumber) ? null : Input.PhoneNumber.Trim();
        user.Department = string.IsNullOrWhiteSpace(Input.Department) ? null : Input.Department.Trim();

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            await LoadDisplayDataAsync(user);
            return Page();
        }

        await _signInManager.RefreshSignInAsync(user);
        StatusMessage = "Your profile has been updated.";
        return RedirectToPage();
    }

    private async Task LoadDisplayDataAsync(ApplicationUser user)
    {
        Username = user.UserName ?? string.Empty;
        Email = user.Email ?? string.Empty;
        CurrentPhoneNumber = user.PhoneNumber;
        CurrentFullName = user.FullName;
        CurrentDepartment = user.Department;

        var roles = await _userManager.GetRolesAsync(user);
        RoleName = roles.Count > 0 ? string.Join(", ", roles) : "Requester";
    }
}