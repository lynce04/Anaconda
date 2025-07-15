using Conda_AI.AIAPI;
using Conda_AI.AIAPI.Ollama;

namespace Conda_AI.Service;

public class OllamaApiService : ApiRequestClient<OllamaResponse>
{
    protected override string GetBaseUri() => "https://f2ki-h100-1.f2.htw-berlin.de:11435";

    protected override string GetModelName() => "deepseek-r1:8b";
}