using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Admin;

[Authorize(Roles = "Administrator")]
public class UsersModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public UsersModel(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    // One row of the table: the user, role, and lockout status
    public class UserRow
    {
        public ApplicationUser User { get; set; } = default!;
        public string Role { get; set; } = string.Empty;
        public bool IsLockedOut { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
    }

    public List<UserRow> Rows { get; private set; } = new();
    public string[] AllRoles => DbInitializer.Roles;
    public string? CurrentUserId { get; private set; }

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        CurrentUserId = _userManager.GetUserId(User);

        var users = await _userManager.Users
            .OrderBy(user => user.FullName)
            .ToListAsync();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var isLockedOut = await _userManager.IsLockedOutAsync(user);
            Rows.Add(new UserRow
            {
                User = user,
                Role = roles.FirstOrDefault() ?? "Requester",
                IsLockedOut = isLockedOut,
                LockoutEnd = isLockedOut ? user.LockoutEnd : null
            });
        }
    }

    // Activate / deactivate a user
    public async Task<IActionResult> OnPostToggleActiveAsync(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            ErrorMessage = "Invalid user ID.";
            return RedirectToPage();
        }

        // An admin must not lock himself out
        if (id == _userManager.GetUserId(User))
        {
            ErrorMessage = "You cannot deactivate your own account.";
            return RedirectToPage();
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
            return NotFound();

        user.IsActive = !user.IsActive;
        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            ErrorMessage = string.Join(" ", updateResult.Errors.Select(e => e.Description));
            return RedirectToPage();
        }

        if (user.IsActive)
        {
            StatusMessage = $"{user.FullName} is now active.";
        }
        else
        {
            // Changing the security stamp signs the user out right away
            var stampResult = await _userManager.UpdateSecurityStampAsync(user);
            if (!stampResult.Succeeded)
            {
                ErrorMessage = string.Join(" ", stampResult.Errors.Select(e => e.Description));
                return RedirectToPage();
            }

            StatusMessage = $"{user.FullName} was deactivated." + await OpenTicketsWarningAsync(user);
        }

        return RedirectToPage();
    }

    // Unlock a locked-out user
    public async Task<IActionResult> OnPostUnlockAsync(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            ErrorMessage = "Invalid user ID.";
            return RedirectToPage();
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
            return NotFound();

        var unlockResult = await _userManager.SetLockoutEndDateAsync(user, null);
        if (!unlockResult.Succeeded)
        {
            ErrorMessage = string.Join(" ", unlockResult.Errors.Select(e => e.Description));
            return RedirectToPage();
        }

        var resetResult = await _userManager.ResetAccessFailedCountAsync(user);
        if (!resetResult.Succeeded)
        {
            ErrorMessage = string.Join(" ", resetResult.Errors.Select(e => e.Description));
            return RedirectToPage();
        }

        StatusMessage = $"{user.FullName} has been unlocked.";
        return RedirectToPage();
    }

    // Change the role of a user
    public async Task<IActionResult> OnPostChangeRoleAsync(string? id, string? role)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            ErrorMessage = "Invalid user ID.";
            return RedirectToPage();
        }

        if (string.IsNullOrWhiteSpace(role) || !DbInitializer.Roles.Contains(role))
        {
            ErrorMessage = "Invalid role.";
            return RedirectToPage();
        }

        // An admin must not remove his own admin role
        if (id == _userManager.GetUserId(User))
        {
            ErrorMessage = "You cannot change your own role.";
            return RedirectToPage();
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
            return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Contains(role) && currentRoles.Count == 1)
        {
            ErrorMessage = $"{user.FullName} already has this role.";
            return RedirectToPage();
        }

        var wasAgent = currentRoles.Contains("SupportAgent");

        var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
        if (!removeResult.Succeeded)
        {
            ErrorMessage = string.Join(" ", removeResult.Errors.Select(e => e.Description));
            return RedirectToPage();
        }

        var addResult = await _userManager.AddToRoleAsync(user, role);
        if (!addResult.Succeeded)
        {
            ErrorMessage = string.Join(" ", addResult.Errors.Select(e => e.Description));
            return RedirectToPage();
        }

        // The user must sign in again so the new role is used
        var stampResult = await _userManager.UpdateSecurityStampAsync(user);
        if (!stampResult.Succeeded)
        {
            ErrorMessage = string.Join(" ", stampResult.Errors.Select(e => e.Description));
            return RedirectToPage();
        }

        StatusMessage = $"{user.FullName} is now {role}.";
        if (wasAgent && role != "SupportAgent")
            StatusMessage += await OpenTicketsWarningAsync(user);

        return RedirectToPage();
    }

    // If an agent still has open tickets, remind the admin to reassign them
    private async Task<string> OpenTicketsWarningAsync(ApplicationUser user)
    {
        var count = await _context.Tickets.CountAsync(ticket =>
            ticket.AssignedAgentId == user.Id &&
            ticket.Status != "Resolved" &&
            ticket.Status != "Closed");

        return count > 0
            ? $" Warning: {count} open ticket(s) are still assigned to this user. Please reassign them from Manage Tickets."
            : string.Empty;
    }
}
