using Conda_AI.Model;
using Newtonsoft.Json;

namespace Conda_AI.AIAPI.Ollama;

public class OllamaApiMessageContent
{
    [JsonProperty("intent")]
    public OllamaApiMessageIntent Intent { get; set; }
   
    [JsonProperty("answer")]
    public string? Answer { get; set; }
    
    [JsonProperty("task")]
    public TaskModel? Task { get; set; }
    
    [JsonProperty("update")]
    public UpdatePayload Update { get; set; }
}