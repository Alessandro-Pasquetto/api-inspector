using Microsoft.AspNetCore.Mvc;
using api_inspector.Models;

namespace api_inspector.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestController : ControllerBase
{
    [HttpPost]
    public IActionResult SendRequest([FromBody] ApiRequest request)
    {
        return Ok(request);
    }
}