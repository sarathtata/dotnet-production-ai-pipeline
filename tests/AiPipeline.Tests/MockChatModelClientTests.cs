using AiPipeline.Core.Contracts;
using AiPipeline.Core.Validation;
using AiPipeline.Infrastructure.Chat;

namespace AiPipeline.Tests;

public sealed class MockChatModelClientTests
{
    [Fact]
    public async Task MockChatModelClient_ReturnsStructuredSyntheticResponse()
    {
        var client = new MockChatModelClient();

        var response = await client.GetResponseAsync("What is in the profile?", CancellationToken.None);

        Assert.Equal("Synthetic answer for: What is in the profile?", response.Answer);
        Assert.Contains("synthetic-profile.md#overview", response.Citations);
        Assert.Equal("mock", response.Model);
        Assert.False(response.Cached);
        Assert.InRange(response.Confidence, 0, 1);
        Assert.False(string.IsNullOrWhiteSpace(response.RequestId));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("\t\r\n")]
    public void ChatRequestValidator_RejectsEmptyOrWhitespaceQuestion(string question)
    {
        Assert.False(ChatRequestValidator.IsValid(new ChatRequest(question)));
    }

    [Fact]
    public void ChatRequestValidator_AcceptsQuestionWithContent()
    {
        Assert.True(ChatRequestValidator.IsValid(new ChatRequest("What is in the profile?")));
    }
}
