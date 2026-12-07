
using Microsoft.AspNetCore.Mvc;
using api_inspector.Models;
using api_inspector.Services;

namespace api_inspector.Controllers;

[ApiController]
[Route("api/history")]
public class HistoryController : ControllerBase
{
    private readonly HistoryService _historyService;

    public HistoryController(HistoryService historyService)
    {
        _historyService = historyService;
    }

    [HttpGet]
    public async Task<ActionResult<List<RequestHistory>>> GetHistory()
    {
        var history = await _historyService.GetAllAsync();

        return Ok(history);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAllHistory()
    {
        await _historyService.DeleteAllAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHistory(int id)
    {
        var deleted = await _historyService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

}
