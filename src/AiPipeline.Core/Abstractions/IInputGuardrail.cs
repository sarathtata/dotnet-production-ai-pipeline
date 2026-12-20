using AiPipeline.Core.Contracts;

namespace AiPipeline.Core.Abstractions;

public interface IInputGuardrail
{
    GuardrailDecision Evaluate(string question);
}
