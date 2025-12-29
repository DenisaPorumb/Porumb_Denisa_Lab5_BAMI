using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Porumb_Denisa_Lab5.Models;

namespace Porumb_Denisa_Lab5.Services
{
    public class RiskPredictionService : IRiskPredictionService
    {
        private readonly HttpClient _httpClient;
        public RiskPredictionService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<string> PredictRiskAsync(RiskInput input)
        {
            // POST către /predict
            var response = await _httpClient.PostAsJsonAsync("/predict", input);
            response.EnsureSuccessStatusCode();

            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Structura exactă a răspunsului depinde de API.
            // De obicei, Model Builder generează un JSON de forma:
            // { "Prediction": "Moderate Risk", ... }

            var result = await response.Content.ReadFromJsonAsync<RiskApiResponse>(options);
            return result?.predictedLabel ?? result?.prediction ?? "Câmpul de predicție nu a fost găsit în JSON";
        }

        // clasă internă pentru maparea răspunsului
        private class RiskApiResponse
        {
            public string? predictedLabel { get; set; }
            public string? prediction { get; set; }
        }
    }
}
