namespace PrviProjekat.Core
{
    public class WeatherApiException : Exception
    {
        public int StatusCode { get; } 
        public string? ApiMessage { get; }

        public WeatherApiException(string message, int statusCode, string? apiMessage = null) : base(message)
        {
            StatusCode = statusCode;
            ApiMessage = apiMessage;
        }
    }
}