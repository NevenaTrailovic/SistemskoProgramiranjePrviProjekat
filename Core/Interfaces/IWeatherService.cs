using PrviProjekat.Core.Entities;

namespace PrviProjekat.Core.Interfaces
{
    public interface IWeatherService
    {
        WeatherForecast GetWeather(string query);
    }
}