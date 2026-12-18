using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace Infrastructure.Services
{
    public class DaDataService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _secretKey;

        public DaDataService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["DaData:ApiKey"] ?? "";
            _secretKey = config["DaData:SecretKey"] ?? "";
        }

        // Подсказки адресов
        public async Task<string> SuggestAddressAsync(string query)
        {
            var request = new HttpRequestMessage(HttpMethod.Post,
                "https://suggestions.dadata.ru/suggestions/api/4_1/rs/suggest/address");
            request.Headers.Add("Authorization", $"Token {_apiKey}");
            request.Headers.Add("Accept", "application/json");
            request.Content = JsonContent.Create(new { query = query, count = 10 });

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        // Стандартизация + индекс
        public async Task<string> GetCleanAddressAsync(string address)
        {
            var request = new HttpRequestMessage(HttpMethod.Post,
                "https://cleaner.dadata.ru/api/v1/clean/address");
            request.Headers.Add("Authorization", $"Token {_apiKey}");
            request.Headers.Add("X-Secret", _secretKey);
            request.Headers.Add("Accept", "application/json");
            // Clean API принимает массив строк
            request.Content = JsonContent.Create(new[] { address });

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}