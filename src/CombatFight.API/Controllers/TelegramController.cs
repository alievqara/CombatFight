using Microsoft.AspNetCore.Mvc;

namespace CombatFight.API.Controllers;

[ApiController]
[Route("api/telegram")]
public sealed class TelegramController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult Status() => Ok(new
    {
        status = "running",
        mode = "hosted polling"
    });
}
