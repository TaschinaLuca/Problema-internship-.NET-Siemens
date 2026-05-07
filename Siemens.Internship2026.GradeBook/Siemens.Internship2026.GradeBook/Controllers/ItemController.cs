using Microsoft.AspNetCore.Mvc;
using Siemens.Internship2026.GradeBook.Interfaces;

namespace Siemens.Internship2026.GradeBook.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemController : ControllerBase
{
    private readonly IItemService _service;
    private readonly ILogger<ItemController> _logger;

    public ItemController(IItemService service, ILogger<ItemController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("GET api/item called at {Time}", DateTime.UtcNow);

        var response = await _service.GetActiveItemsWithStatisticsAsync();

        _logger.LogInformation("Returning {Count} items, average value: {Average}",
            response.TotalCount, response.AverageValue);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        _logger.LogInformation("GET api/item/{Id} called", id);

        if (id <= 0)
        {
            _logger.LogWarning("Invalid id requested: {Id}", id);
            return BadRequest("Id must be a positive integer.");
        }

        var item = await _service.GetItemByIdAsync(id);

        if (item == null)
        {
            _logger.LogWarning("Item {Id} not found", id);
            return NotFound($"Item with Id {id} was not found.");
        }

        return Ok(item);
    }

    [HttpGet("top")]
    public async Task<IActionResult> GetTopGrades([FromQuery] int n)
    {
        _logger.LogInformation("GET api/item/top?n={N} called", n);

        if (n <= 0) return BadRequest("N must be greater than 0");

        var topGrades = await _service.GetTopPassingGradesAsync(n);

        return Ok(topGrades);
    }
}
