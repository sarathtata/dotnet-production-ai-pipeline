using AiPipeline.Core.Abstractions;
using AiPipeline.Core.Contracts;
using AiPipeline.Core.Validation;
using Microsoft.AspNetCore.Mvc;

namespace AiPipeline.Api.Controllers;

[ApiController]
[Route("api/chat")]
public sealed class ChatController(
    IChatModelClient chatModelClient,
    IInputGuardrail inputGuardrail,
    IAnswerCache answerCache) : ControllerBase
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

        var sanitizedQuestion = guardrailDecision.SanitizedQuestion;
        if (answerCache.TryGet(sanitizedQuestion, out var cachedResponse))
        {
            return Ok(new ChatResponse(
                cachedResponse.Answer,
                cachedResponse.Citations,
                cachedResponse.Confidence,
                Cached: true,
                cachedResponse.Model,
                Guid.NewGuid().ToString("N")));
        }

        var response = await chatModelClient.GetResponseAsync(
            sanitizedQuestion,
            cancellationToken);
        var uncachedResponse = response with { Cached = false };
        answerCache.Set(sanitizedQuestion, uncachedResponse);
        return Ok(uncachedResponse);
    }
}
