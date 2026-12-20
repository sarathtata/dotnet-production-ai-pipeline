using AiPipeline.Core.Abstractions;
using AiPipeline.Core.Contracts;
using AiPipeline.Core.Validation;
using Microsoft.AspNetCore.Mvc;

namespace AiPipeline.Api.Controllers;

[ApiController]
[Route("api/chat")]
public sealed class ChatController(
    IChatModelClient chatModelClient,
    IInputGuardrail inputGuardrail) : ControllerBase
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

        var guardrailDecision = inputGuardrail.Evaluate(request.Question);
        if (!guardrailDecision.Allowed)
        {
            return BadRequest(new
            {
                error = "input_blocked",
                violations = guardrailDecision.Violations
            });
        }

        var response = await chatModelClient.GetResponseAsync(
            guardrailDecision.SanitizedQuestion,
            cancellationToken);
        return Ok(response);
    }
}
