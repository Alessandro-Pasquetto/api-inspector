
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using api_inspector.Data;
using api_inspector.Models;
using api_inspector.Services;

namespace api_inspector.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestController : ControllerBase
{
    private readonly RequestService _requestService;
    private readonly AppDbContext _dbContext;

    public RequestController(
        RequestService requestService,
        AppDbContext dbContext)
    {
        _requestService = requestService;
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse>> SendRequest(
        [FromBody] ApiRequest request)
    {
        var response = await _requestService.SendAsync(request);

        return Ok(response);
    }
    
}
