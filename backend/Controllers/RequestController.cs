
using Microsoft.AspNetCore.Mvc;
using api_inspector.Models;
using api_inspector.Services;

namespace api_inspector.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestController : ControllerBase
{
    private readonly RequestService _requestService;

    public RequestController(RequestService requestService)
    {
        _requestService = requestService;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse>> SendRequest(
        [FromBody] ApiRequest request)
    {
        var response = await _requestService.SendAsync(request);

        return Ok(response);
    }
}
