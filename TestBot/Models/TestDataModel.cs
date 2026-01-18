using System.Text.Json.Serialization;

namespace TestBot.Models;

public class TestDataModel
{
    [JsonPropertyName("testData")]
    public List<PromptResponse> TestData { get; set; } = new();
}

public class PromptResponse
{
    [JsonPropertyName("prompt")]
    public string Prompt { get; set; } = string.Empty;

    [JsonPropertyName("response")]
    public string Response { get; set; } = string.Empty;
}