using CountryGwp.Domain.Exceptions;
using CountryGwp.Domain.Interfaces.Services;
using CountryGwp.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace CountryGwp.Controllers;

[ApiController]
[Route("server/api/gwp")]
public class CountryGwpController : ControllerBase
{
    private readonly IGwpService _gwpService;
    private readonly ILogger<CountryGwpController> _logger;

    public CountryGwpController(IGwpService gwpService, ILogger<CountryGwpController> logger)
    {
        _gwpService = gwpService;
        _logger = logger;
    }

    /// <summary>
    /// Average GWP over 2008-2015 for the selected lines of business in a country.
    /// Returns a map of line-of-business to average GWP.
    /// </summary>
    [HttpPost("avg")]
    [ProducesResponseType(typeof(IReadOnlyDictionary<string, double>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAverage(
        [FromBody] GwpAverageRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var averages = await _gwpService.GetAverageGwpAsync(request, cancellationToken);
            return Ok(averages);
        }
        catch (CountryNotFoundException ex)
        {
            _logger.LogInformation("{Message}", ex.Message);
            return NotFound(new ProblemDetails
            {
                Title = "Country not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "{Action} - something went wrong", nameof(GetAverage));
            return StatusCode(StatusCodes.Status500InternalServerError, new ProblemDetails
            {
                Title = "An unexpected error occurred.",
                Detail = ex.Message,
                Status = StatusCodes.Status500InternalServerError
            });
        }
    }
}
