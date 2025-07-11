namespace Conda_AI.AIAPI.OpenAi;

public class OpenAiResponse
{
    public DateTime created_at { get; set; }
    public string error { get; set; }
    public string model { get; set; }
    public OpenAiOutput output { get; set; }
}

public class OpenAiOutput
{
    public string type { get; set; }
    public string status { get; set; }
    public OpenAiOutputContent content { get; set; }
}

public class OpenAiOutputContent
{
    public string text { get; set; }
}