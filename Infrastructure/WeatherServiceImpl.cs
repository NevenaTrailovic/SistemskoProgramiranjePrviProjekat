using System.Text.Json;
using PrviProjekat.Configuration;
using PrviProjekat.Core;
using PrviProjekat.Core.Entities;
using PrviProjekat.Core.Interfaces;
using PrviProjekat.Infrastructure.Mappers;

namespace PrviProjekat.Infrastructure
{
    public class WeatherServiceImpl : IWeatherService
    {
        private readonly AppSettings _settings;
        private readonly HttpClient _httpClient = new();

        public WeatherServiceImpl(AppSettings settings)
        {
            _settings = settings;
        }

        public WeatherForecast GetWeather(string query)
        {
            var url = _settings.GetApiUrl(query);
            
            try
            {
                var response = _httpClient.GetAsync(url).Result;

                if (!response.IsSuccessStatusCode)
                {
                    string? apiErrorMessage = null;

                    var errorJson = response.Content.ReadAsStringAsync().Result;
                    using var doc = JsonDocument.Parse(errorJson);
                    if (doc.RootElement.TryGetProperty("error", out var err))
                    {
                        apiErrorMessage = err.GetProperty("message").GetString();
                    }

                    throw new WeatherApiException($"Weather API greška: {response.StatusCode}", (int)response.StatusCode,apiErrorMessage);
                }

                var json = response.Content.ReadAsStringAsync().Result;
                return WeatherMapper.MapFromJson(json);
            }
            catch (HttpRequestException ex)
            {
                throw new WeatherApiException("Greška prilikom povezivanja sa Weather API-jem.", 0, ex.Message);
            }
            catch (TaskCanceledException)
            {
                throw new WeatherApiException("Zahtev ka Weather API-ju je istekao.", 0);
            }
        }
    }
}