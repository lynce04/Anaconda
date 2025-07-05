using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Conda_AI.Service.ApiService
{
    public class OllamaApi : ApiRequestClient<ApiResponse>
    {
        protected override string GetBaseUri() => "https://f2ki-h100-1.f2.htw-berlin.de:11435";

        protected override string GetPrompt(string userInput) =>
            $"Extract intent, Location and date from this:\n\"{userInput}\"\nReturn JSON";

        protected override string GetModelName() => "deepseek-r1:8b";

        protected virtual string GetFormatKeyName() => "format";

        protected override ApiResponse ParseResponse(string rawResult)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var result = JsonSerializer.Deserialize<ApiResponse>(rawResult, options);

                if (result == null)
                {
                    throw new Exception("Deserialized object is null");
                }

                return result;
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    model = null,
                    created_at = DateTime.MinValue,
                    done = false,
                    message = new ApiMessage
                    {
                        role = "error",
                        content = $" An Error occured when parsing response: {ex.Message}"
                    }
                };
            }
        }
    }
}
