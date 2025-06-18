using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
namespace Conda_AI.Service.ApiService
{
        public class OllamaService
        {
            private readonly OllamaApi _ollamaApi;


            public async Task<ApiResponse> TreatAndSaveResult(string userInput)
            {
                var options = new ApiRequestOptions
                {
                    format = "json",
                    Apikey = null
                };

                try
                {
                var rawResult = await _ollamaApi.PostRequest(userInput, options, null);

                    var parsed = ParseJsonFields(rawResult.response); // converts the Json to string

                    var fullResponse = new ApiResponse
                    {
                        Intent = parsed.intent,
                        Location = parsed.location,
                        Date = parsed.date,

                        Model = rawResult.Model,
                        CreatedAt = rawResult.CreatedAt,
                        response = rawResult.response,
                        Success = rawResult.Success,
                        ErrorMessage = rawResult.ErrorMessage
                    };

                //save it now  in the daten bank but how??

#

                return fullResponse;
                }
                catch (Exception ex)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        ErrorMessage = $"failed: {ex.Message}"
                    };
                }
            }

            public (string? intent, string? location, string? date) ParseJsonFields(string json)// because i wantzed to extract just some fields 
            {
                try
                {
                    var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    return (
                        root.TryGetProperty("intent", out var i) ? i.GetString() : null,
                        root.TryGetProperty("location", out var l) ? l.GetString() : null,
                        root.TryGetProperty("date", out var d) ? d.GetString() : null
                    );
                }
                catch
                {
                    return (null, null, null);
                }
            }
        }
    }


