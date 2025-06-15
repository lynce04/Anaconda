using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Conda_AI.Service.ApiService
{
    public class OllamaApi : ApiRequestClient<ApiResponse>
    {
        protected override string GetBaseUri() => "https://f2ki-h100-1.f2.htw-berlin.de:11435";

        protected override string GetPrompt(string userInput) =>
            $"Extract intent,Location and date from this:\n\"{userInput}\"\nReturn Json";
        protected override string GetModelName() => "deepseek-r1:8b";
        protected virtual string GetFormatKeyName() => "format";

        protected override ApiResponse ParseResponse(string rawResult) // deserialises the Response into a custom response syntax

        {
            var convertedResult = JsonSerializer.Deserialize<OllamaRawResponse>(rawResult);

            if (convertedResult == null)
            {
                return new ApiResponse
                {
                    Success = false,
                    ErrorMessage = " Failed to Deserialize the raw Result"
                };
            }
            return new ApiResponse
            {
                response = convertedResult.response,
                Model = convertedResult.Model,
                CreatedAt = DateTime.TryParse(convertedResult.CreatedAt, out var dateTime) ? dateTime : null,
                Success = true
            };

        }
    }
}
