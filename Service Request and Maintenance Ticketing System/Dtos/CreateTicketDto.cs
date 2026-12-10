using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Service_Request_and_Maintenance_Ticketing_System.Dtos;

public class CreateTicketDto
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    [Display(Name = "Subject")]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Category")]
    [Range(1, int.MaxValue)]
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
