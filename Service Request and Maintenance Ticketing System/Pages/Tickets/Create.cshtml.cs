using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Service_Request_and_Maintenance_Ticketing_System.Data;
using Service_Request_and_Maintenance_Ticketing_System.Model;
using Service_Request_and_Maintenance_Ticketing_System.Services;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages.Tickets;

[Authorize]
public class CreateModel : PageModel
{
    private const long MaximumAttachmentSize = 5 * 1024 * 1024;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;
    private readonly INotificationService _notifications;

    public CreateModel(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment environment,
        INotificationService notifications)
    {
        _context = context;
        _userManager = userManager;
        _environment = environment;
        _notifications = notifications;
    }

    [BindProperty]
    public TicketInput Ticket { get; set; } = new();

    public SelectList Categories { get; private set; } = new(Enumerable.Empty<SelectListItem>());

    public List<CategoryOption> CategoryOptions { get; private set; } = [];

    public sealed class CategoryOption
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Description { get; init; }
    }

    [TempData]
    public string? StatusMessage { get; set; }

    public sealed class TicketInput
    {
        [Required]
        [StringLength(150, MinimumLength = 3)]
        [Display(Name = "Subject")]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(20)]
        public string Priority { get; set; } = "Medium";

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        [StringLength(2000, MinimumLength = 5)]
        public string Description { get; set; } = string.Empty;

        public IFormFile? Attachment { get; set; }
    }

    public async Task OnGetAsync()
    {
        await LoadCategoriesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!new[] { "Low", "Medium", "High", "Urgent" }.Contains(Ticket.Priority))
            ModelState.AddModelError("Ticket.Priority", "Select a valid priority.");

        if (Ticket.Attachment is not null)
            await ValidateAttachmentAsync(Ticket.Attachment);

        if (!await _context.TicketCategory.AnyAsync(category =>
                category.Id == Ticket.CategoryId && category.IsActive))
            ModelState.AddModelError("Ticket.CategoryId", "Select an active category.");

        var requesterId = _userManager.GetUserId(User);
        if (requesterId is null)
            return Challenge();

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return Page();
        }

        var now = DateTime.UtcNow;
        var ticketNumber = $"TKT-{Guid.NewGuid()}";

        var ticket = new Ticket
        {
            TicketNumber = ticketNumber,
            Subject = Ticket.Subject.Trim(),
            Description = Ticket.Description.Trim(),
            Location = Ticket.Location.Trim(),
            CategoryId = Ticket.CategoryId,
            RequesterId = requesterId,
            Priority = Ticket.Priority,
            Status = "Open",
            CreatedAt = now
        };

        string? storedFilePath = null;
        try
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            _context.TicketStatusHistories.Add(new TicketStatusHistory
            {
                TicketId = ticket.Id,
                OldStatus = "New",
                NewStatus = "Open",
                ChangedById = requesterId,
                ChangedAt = now,
                Note = "Ticket created."
            });

            var admins = await _userManager.GetUsersInRoleAsync("Administrator");
            foreach (var admin in admins)
            {
                if (admin.IsActive && admin.Id != requesterId)
                {
                    _notifications.Add(
                        admin.Id,
                        ticket.Id,
                        $"New ticket {ticket.TicketNumber} created: {ticket.Subject}.");
                }
            }

            if (Ticket.Attachment is not null)
            {
                var extension = Path.GetExtension(Ticket.Attachment.FileName).ToLowerInvariant();
                var contentType = GetAllowedContentType(extension)
                    ?? throw new InvalidOperationException("The attachment type was not validated.");
                var storedFileName = $"{Guid.NewGuid():N}{extension}";
                var uploadDirectory = Path.Combine(_environment.ContentRootPath, "App_Data", "TicketUploads");
                Directory.CreateDirectory(uploadDirectory);
                storedFilePath = Path.Combine(uploadDirectory, storedFileName);

                await using (var fileStream = new FileStream(
                    storedFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    await Ticket.Attachment.CopyToAsync(fileStream);
                }

                var originalFileName = Path.GetFileName(Ticket.Attachment.FileName);
                if (originalFileName.Length > 255)
                    originalFileName = originalFileName[^255..];

                _context.TicketAttachments.Add(new TicketAttachment
                {
                    TicketId = ticket.Id,
                    UploadedById = requesterId,
                    FileName = originalFileName,
                    StoredFileName = storedFileName,
                    ContentType = contentType,
                    FileSize = Ticket.Attachment.Length,
                    UploadedAt = now
                });
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            if (storedFilePath is not null && System.IO.File.Exists(storedFilePath))
                System.IO.File.Delete(storedFilePath);

            throw;
        }

        return RedirectToPage("/Tickets/Details", new { id = ticket.TicketNumber });
    }

    private async Task LoadCategoriesAsync()
    {
        CategoryOptions = await _context.TicketCategory
            .AsNoTracking()
            .Where(category => category.IsActive)
            .OrderBy(category => category.Name)
            .Select(category => new CategoryOption
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            })
            .ToListAsync();

        Categories = new SelectList(CategoryOptions, nameof(CategoryOption.Id), nameof(CategoryOption.Name), Ticket.CategoryId);
    }

    private async Task ValidateAttachmentAsync(IFormFile attachment)
    {
        if (attachment.Length is <= 0 or > MaximumAttachmentSize)
        {
            ModelState.AddModelError("Ticket.Attachment", "Choose an image no larger than 5 MB.");
            return;
        }

        var extension = Path.GetExtension(attachment.FileName).ToLowerInvariant();
        var expectedContentType = GetAllowedContentType(extension);
        if (expectedContentType is null ||
            !string.Equals(attachment.ContentType, expectedContentType, StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("Ticket.Attachment", "Upload a valid JPEG, PNG, GIF, or WebP image.");
            return;
        }

        var header = new byte[12];
        var bytesRead = 0;
        await using (var stream = attachment.OpenReadStream())
        {
            while (bytesRead < header.Length)
            {
                var read = await stream.ReadAsync(header.AsMemory(bytesRead));
                if (read == 0)
                    break;
                bytesRead += read;
            }
        }

        var validSignature = extension switch
        {
            ".jpg" or ".jpeg" => bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => bytesRead >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
            ".gif" => bytesRead >= 6 && (Encoding.ASCII.GetString(header, 0, 6) is "GIF87a" or "GIF89a"),
            ".webp" => bytesRead >= 12 &&
                       Encoding.ASCII.GetString(header, 0, 4) == "RIFF" &&
                       Encoding.ASCII.GetString(header, 8, 4) == "WEBP",
            _ => false
        };

        if (!validSignature)
            ModelState.AddModelError("Ticket.Attachment", "The uploaded file content does not match its image type.");
    }

    private static string? GetAllowedContentType(string extension) => extension switch
    {
        ".jpg" or ".jpeg" => "image/jpeg",
        ".png" => "image/png",
        ".gif" => "image/gif",
        ".webp" => "image/webp",
        _ => null
    };
}
