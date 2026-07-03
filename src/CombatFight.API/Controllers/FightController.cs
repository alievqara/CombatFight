using CombatFight.Domain.Entities;
using CombatFight.GameEngine.Engines;
using Microsoft.AspNetCore.Mvc;

namespace CombatFight.API.Controllers;

[ApiController]
[Route("api/fight")]
public class FightController : ControllerBase
{
    [HttpGet]
    public IActionResult StartFight()
    {
        var lion = new Fighter
        {
            Name = "Blaze King",
            Damage = 90,
            Defense = 50,
            Speed = 60,
            Health = 500
        };

        var bear = new Fighter
        {
            Name = "Thunder Bear",
            Damage = 70,
            Defense = 80,
            Speed = 30,
            Health = 700
        };

        var engine = new FightEngine();

        var result = engine.StartFight(lion, bear);

        return Ok(result);
    }
}
