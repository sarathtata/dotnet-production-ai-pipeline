using AiPipeline.Core.Abstractions;
using AiPipeline.Infrastructure.Caching;
using AiPipeline.Infrastructure.Chat;
using AiPipeline.Infrastructure.Guardrails;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<IChatModelClient, MockChatModelClient>();
builder.Services.AddSingleton<IInputGuardrail, DeterministicInputGuardrail>();
builder.Services.AddSingleton<IAnswerCache, InMemoryAnswerCache>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
