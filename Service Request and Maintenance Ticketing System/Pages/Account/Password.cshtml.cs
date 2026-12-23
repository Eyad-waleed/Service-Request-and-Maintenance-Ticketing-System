using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Account;

public class PasswordModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<PasswordModel> _logger;

    public PasswordModel(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IWebHostEnvironment environment,
        ILogger<PasswordModel> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _environment = environment;
        _logger = logger;
    }

    // "change" (signed-in), "forgot" (request reset), or "reset" (has email + code)
    public string Mode { get; private set; } = "forgot";
    public bool Done { get; private set; }
    public string? StatusMessage { get; private set; }
    public string? DevResetLink { get; private set; }

    [BindProperty]
    public string? Email { get; set; }

    [BindProperty]
    public string? Code { get; set; }

    [BindProperty]
    [DataType(DataType.Password)]
    [Display(Name = "Current Password")]
    public string? CurrentPassword { get; set; }

    [BindProperty]
    [DataType(DataType.Password)]
    [MinLength(6)]
    [Display(Name = "New Password")]
    public string? NewPassword { get; set; }

    [BindProperty]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm New Password")]
    public string? ConfirmPassword { get; set; }

    public IActionResult OnGet(string? mode = null, string? email = null, string? code = null)
    {
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(code))
        {
            Mode = "reset";
            Email = email;
            Code = code;
            return Page();
        }

        if (string.Equals(mode, "change", StringComparison.OrdinalIgnoreCase))
        {
            if (User.Identity?.IsAuthenticated != true)
                return RedirectToPage("/Account/Login");

            Mode = "change";
            return Page();
        }

        Mode = "forgot";
        return Page();
    }

    public async Task<IActionResult> OnPostChangeAsync()
    {
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToPage("/Account/Login");

        Mode = "change";

        if (string.IsNullOrEmpty(CurrentPassword))
            ModelState.AddModelError(nameof(CurrentPassword), "Current password is required.");
        if (string.IsNullOrEmpty(NewPassword))
            ModelState.AddModelError(nameof(NewPassword), "New password is required.");
        else if (NewPassword == CurrentPassword)
            ModelState.AddModelError(nameof(NewPassword), "The new password must be different from your current password.");

        if (!ModelState.IsValid)
            return Page();

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
            return RedirectToPage("/Account/Login");

        var result = await _userManager.ChangePasswordAsync(user, CurrentPassword!, NewPassword!);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        // Refresh the cookie immediately because security stamp validation runs on every request
        await _signInManager.RefreshSignInAsync(user);
        Done = true;
        StatusMessage = "Your password has been changed.";
        return Page();
    }

    public async Task<IActionResult> OnPostForgotAsync()
    {
        Mode = "forgot";

        if (string.IsNullOrWhiteSpace(Email) || !new EmailAddressAttribute().IsValid(Email))
        {
            ModelState.AddModelError(nameof(Email), "Enter a valid email address.");
            return Page();
        }

        Done = true;
        StatusMessage = $"If an active account exists for {Email.Trim()}, a password reset link has been generated.";

        var user = await _userManager.FindByEmailAsync(Email.Trim());
        if (user is null || !user.IsActive)
            return Page();

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var resetLink = Url.Page(
            "/Account/Password",
            pageHandler: null,
            values: new { email = user.Email, code = encodedToken },
            protocol: Request.Scheme);

        if (_environment.IsDevelopment() && !string.IsNullOrEmpty(resetLink))
        {
            // No SMTP server configured yet: surface the reset link only in Development
            _logger.LogInformation("Development password reset link for {Email}: {ResetLink}", user.Email, resetLink);
            DevResetLink = resetLink;
        }
        else
        {
            // Hook up your email sender here in Production
            _logger.LogInformation("Password reset requested; email delivery is not configured.");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostResetAsync()
    {
        Mode = "reset";

        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Code))
        {
            ModelState.AddModelError(string.Empty, "The password reset link is invalid.");
            return Page();
        }
        if (string.IsNullOrEmpty(NewPassword))
            ModelState.AddModelError(nameof(NewPassword), "New password is required.");

        if (!ModelState.IsValid)
            return Page();

        var user = await _userManager.FindByEmailAsync(Email.Trim());
        if (user is null || !user.IsActive)
        {
            Done = true;
            StatusMessage = "Your password has been reset. You can now sign in with your new password.";
            return Page();
        }

        string decodedToken;
        try
        {
            decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(Code));
        }
        catch (FormatException)
        {
            ModelState.AddModelError(string.Empty, "The password reset link is invalid.");
            return Page();
        }

        var result = await _userManager.ResetPasswordAsync(user, decodedToken, NewPassword!);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        Done = true;
        StatusMessage = "Your password has been reset. You can now sign in with your new password.";
        return Page();
    }
}
