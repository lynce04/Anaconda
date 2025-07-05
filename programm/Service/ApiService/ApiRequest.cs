using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Conda_AI.Service.ApiService
{
    public abstract class ApiRequestClient<TResponse>
    {
        protected readonly HttpClient httpClient;
        protected abstract string GetBaseUri();

        protected abstract string GetPrompt(string userInput); //converts the userinput in the accepted format for the given provider
        protected abstract string GetModelName();

        protected virtual string GetFormatKeyName() => "format";

        protected abstract TResponse ParseResponse(string rawResult);

        protected bool stream = false;


        public ApiRequestClient(HttpClient? Client = null)
        {
            httpClient = Client ?? new HttpClient();
        }
        public async Task<TResponse> PostRequest(string userInput, ApiRequestOptions options, string endpoint)
        {
            var body = new Dictionary<string, object>();

            body.Add("model", GetModelName());
            body.Add("prompt", GetPrompt(userInput));
            body.Add(GetFormatKeyName(), options.format);

            if (options.ExtraOptions.Any() == true)
            {
                body = options.ExtraOptions.Concat(body.Where(kvp => !options.ExtraOptions.ContainsKey(kvp.Key)))  //filters out all elements of body that are already
                                                                                                                   //in extraoptions and concatenates the rest to extraoptions
                                              .ToDictionary(Kvp => Kvp.Key, kvp => kvp.Value);                          
            }

            if (!string.IsNullOrWhiteSpace(options?.Apikey)) //check for validity of the key
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", options.Apikey);
            }


            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            var fullUri = new Uri(new Uri(GetBaseUri()), endpoint ?? "");
            var response = await httpClient.PostAsync(fullUri, content);

            if (!response.IsSuccessStatusCode) //handle the case where an error occurs
            {
                var falseContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Request failed with status code {response.StatusCode}");
            }

            var rawResult = await response.Content.ReadAsStringAsync(); // undeserialised content of the response

            return ParseResponse(rawResult);

        }

    }
}
