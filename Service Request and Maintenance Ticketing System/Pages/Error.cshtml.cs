using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Service_Request_and_Maintenance_Ticketing_System.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
public class ErrorModel : PageModel
{
    private readonly ILogger<ErrorModel> _logger;

    public ErrorModel(ILogger<ErrorModel> logger)
    {
        _logger = logger;
    }

    public string? RequestId { get; private set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    public int StatusCodeValue { get; private set; }
    public string Heading { get; private set; } = "Something went wrong";
    public string Message { get; private set; } =
        "An unexpected error occurred while processing your request. Please try again or return to the home page.";

    public void OnGet(int? statusCode = null)
    {
        PopulateError(statusCode);
    }

    public void OnPost(int? statusCode = null)
    {
        PopulateError(statusCode);
    }

    private void PopulateError(int? statusCode)
    {
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        StatusCodeValue = statusCode ?? HttpContext.Response.StatusCode;

        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionFeature is not null)
        {
            _logger.LogError(
                exceptionFeature.Error,
                "Unhandled exception on {Path}. RequestId: {RequestId}",
                exceptionFeature.Path,
                RequestId);
        }

        if (StatusCodeValue == StatusCodes.Status404NotFound)
        {
            Heading = "Page not found";
            Message = "The page or resource you requested could not be found.";
        }
        else if (StatusCodeValue == StatusCodes.Status403Forbidden)
        {
            Heading = "Access denied";
            Message = "You do not have permission to perform this action.";
        }
    }
}
