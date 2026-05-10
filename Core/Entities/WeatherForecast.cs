namespace PrviProjekat.Core.Entities
{
    public class WeatherForecast
    {
        public string LocationName { get; set; } = string.Empty;
        public string LocationRegion { get; set; } = string.Empty;
        public string LocationCountry { get; set; } = string.Empty;
        public string CurrentLastUpdated { get; set; } = string.Empty;
        public double CurrentTempC { get; set; }
        public double CurrentFeelsLikeC { get; set; }
        public string CurrentConditionText { get; set; } = string.Empty;
        public double CurrentWindSpeedKph { get; set; } 
        public double CurrentPressureMb { get; set; }
        public AirQuality? AirQuality { get; set; }
        public List<ForecastDay> ForecastDays { get; set; } = [];
        public List<Alert>? Alerts { get; set; }
    }
}