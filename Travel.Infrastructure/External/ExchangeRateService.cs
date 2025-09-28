using System.Net.Http;
using System.Text.Json;
using Travel.Application.Contracts.External;
using Microsoft.Extensions.Configuration;

/*
namespace Travel.Infrastructure.External
{
    public class ExchangeRateService : ICurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public ExchangeRateService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Currency:ApiKey"];
        }

        public async Task<CurrencyResult> ConvertAsync(string fromCurrency, string toCurrency, decimal amount)
        {
            // Construire l'URL avec la clé API
            var url = $"convert?from={fromCurrency}&to={toCurrency}&amount={amount}&access_key={_apiKey}";

            // Appel HTTP
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode(); // plante si code HTTP != 2xx

            // Lire et parser le JSON
            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);

            // Extraire les infos
            var rate = doc.RootElement.GetProperty("info").GetProperty("rate").GetDecimal();
            var result = doc.RootElement.GetProperty("result").GetDecimal();

            return new CurrencyResult
            {
                FromCurrency = fromCurrency,
                ToCurrency = toCurrency,
                Rate = rate,
                ConvertedAmount = result
            };
        }
    }
}


*/
namespace Travel.Infrastructure.External
{
    public class ExchangeRateService : ICurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public ExchangeRateService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Currency:ApiKey"]
                      ?? throw new ArgumentNullException("Currency API key not configured");
        }

        public async Task<CurrencyResult> ConvertAsync(string fromCurrency, string toCurrency, decimal amount)
        {
            try
            {
                var url = $"convert?from={fromCurrency}&to={toCurrency}&amount={amount}&access_key={_apiKey}";
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                // Vérification s'il y a une erreur
                if (root.TryGetProperty("success", out var successProp) && successProp.GetBoolean())
                {
                    var rate = root.GetProperty("info").GetProperty("rate").GetDecimal();
                    var result = root.GetProperty("result").GetDecimal();

                    return new CurrencyResult
                    {
                        FromCurrency = fromCurrency,
                        ToCurrency = toCurrency,
                        Rate = rate,
                        ConvertedAmount = result
                    };
                }
                else if (root.TryGetProperty("error", out var errorProp))
                {
                    var errorInfo = errorProp.GetProperty("info").GetString() ?? "Erreur inconnue de l'API Currency";
                    throw new Exception($"Conversion échouée : {errorInfo}");
                }
                else
                {
                    throw new Exception("Réponse inattendue de l'API Currency");
                }
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Impossible de contacter Currency API : " + ex.Message);
            }
            catch (TaskCanceledException ex)
            {
                throw new Exception("Requête Currency API timeout : " + ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
            /*try
            {
                // Construire l'URL avec la clé API
                var url = $"convert?from={fromCurrency}&to={toCurrency}&amount={amount}&access_key={_apiKey}";
                
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Erreur API Currency : {response.StatusCode}");
                }

                var json = await response.Content.ReadAsStringAsync();
                var doc = JsonDocument.Parse(json);

                // Vérifier le succès de la conversion
                if (!doc.RootElement.GetProperty("success").GetBoolean())
                {
                    var errorInfo = doc.RootElement.GetProperty("error").GetProperty("info").GetString();
                    throw new Exception($"Conversion échouée : {errorInfo}");
                }

                var rate = doc.RootElement.GetProperty("info").GetProperty("rate").GetDecimal();
                var result = doc.RootElement.GetProperty("result").GetDecimal();

                return new CurrencyResult
                {
                    FromCurrency = fromCurrency,
                    ToCurrency = toCurrency,
                    Rate = rate,
                    ConvertedAmount = result
                };
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Impossible de contacter Currency API : " + ex.Message);
            }
            catch (TaskCanceledException ex)
            {
                throw new Exception("Requête Currency API timeout : " + ex.Message);
            }
            catch (Exception)
            {
                throw;
            }
            */
        }
        
    }
}
