using AiPipeline.Core.Abstractions;
using AiPipeline.Core.Contracts;
using AiPipeline.Core.Validation;
using Microsoft.AspNetCore.Mvc;

namespace AiPipeline.Api.Controllers;

[ApiController]
[Route("api/chat")]
public sealed class ChatController(IChatModelClient chatModelClient) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ChatResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ChatResponse>> Post(
        ChatRequest request,
        CancellationToken cancellationToken)
    {
        if (!ChatRequestValidator.IsValid(request))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid chat request",
                Detail = "Question must not be empty."
            });
        }

        var response = await chatModelClient.GetResponseAsync(request.Question, cancellationToken);
        return Ok(response);
    }
}
