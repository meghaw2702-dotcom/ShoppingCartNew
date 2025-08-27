
using System.Net.Http.Json;

namespace ShoppingCart.Services
{
    public class PriceApiClient : IPriceApiClient
    {
        private readonly HttpClient _httpClient;
        public PriceApiClient(HttpClient httpClient) {
            _httpClient = httpClient;
        }
        public async Task<decimal> GetPriceAsync(string productName)
        {
            try
            {
                var response = await _httpClient.GetAsync($"https://equalexperts.github.io/backend-take-home-test-data/{productName}.json");
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    throw new ArgumentException($"Product '{productName}' not found in Price API.");

                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadFromJsonAsync<Dictionary<string, decimal>>();
                return json?["price"] ?? throw new Exception("Price not found in API response.");
            }
            catch (HttpRequestException ex) {
                throw new Exception("Error while connecting to Price API.", ex);
            }

        }
    }
}
