using AiPipeline.Core.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace AiPipeline.Api.Controllers;

[ApiController]
[Route("api/cache")]
public sealed class CacheController(IAnswerCache answerCache) : ControllerBase
{
    [HttpGet("stats")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetStats()
    {
        var stats = answerCache.GetStats();
        var lookups = stats.Hits + stats.Misses;
        var hitRate = lookups == 0 ? 0d : (double)stats.Hits / lookups;

        return Ok(new
        {
            stats.Hits,
            stats.Misses,
            stats.Entries,
            hitRate
        });
    }
}
