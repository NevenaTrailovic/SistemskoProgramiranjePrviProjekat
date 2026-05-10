using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using PrviProjekat.Configuration;
using PrviProjekat.Core;
using PrviProjekat.Core.Interfaces;
using PrviProjekat.Infrastructure.Cache;
using PrviProjekat.Infrastructure.Logging;

namespace PrviProjekat.Web
{
    public class WebServer
    {
        private readonly HttpListener _listener = new();

        private readonly CacheManager _cache;
        private readonly IWeatherService _weatherService;
        private readonly AppSettings _settings;

        public WebServer(AppSettings settings, IWeatherService weatherService, CacheManager cache)
        {
            _settings = settings;
            _weatherService = weatherService;
            _cache = cache;
            _listener.Prefixes.Add(_settings.GetListenerPrefix());
        }

        public void Start()
        {
            _listener.Start();
            Logger.Log($"Web server pokrenut na {_settings.GetListenerPrefix()}");

            while (true)
            {
                var context = _listener.GetContext();
                ThreadPool.QueueUserWorkItem(HandleRequest, context);
            }
        }
      
        private void HandleRequest(object? state)
        {
            var context = (HttpListenerContext)state!;
            var request = context.Request;

            
            string absolutePath = context.Request.Url?.AbsolutePath ?? string.Empty;
            if (absolutePath.Equals("/favicon.ico", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 404;
                context.Response.Close();
                return;
            }

            string? city = request.QueryString["q"];
            string? days = request.QueryString["days"];
            string? aqi = request.QueryString["aqi"];
            string? alerts = request.QueryString["alerts"];
            string customQuery = $"&q={city ?? ""}&days={days ?? ""}&aqi={aqi ?? ""}&alerts={alerts ?? ""}"; 

            if (_cache.TryGet(customQuery, out var cached))
            {
                Logger.Log("Slanje keširanog odgovora.");
                RespondWithJson(context, cached);
                return;
            }

            var result = _cache.GetOrWaitForPendingAsync(customQuery).Result;

            if (result != null)
            {
                Logger.Log("Slanje rezultata iz pending zahteva.");
                RespondWithJson(context, result);
                return;
            }

            try
            {
                var forecast = _weatherService.GetWeather(customQuery);
                _cache.Add(customQuery, forecast);
                _cache.CompletePendingRequest(customQuery, forecast);

                Logger.Log("Novi odgovor dobijen i keširan.");
                RespondWithJson(context, forecast);
            }
            catch (WeatherApiException ex)
            {
                Logger.Log($"Greška: {ex.ApiMessage ?? ex.Message}");
                _cache.FailPendingRequest(customQuery, ex);
                context.Response.StatusCode = ex.StatusCode != 0 ? ex.StatusCode : 500;

                RespondWithText(context, ex.ApiMessage ?? ex.Message);
            }
        }

        private void RespondWithJson(HttpListenerContext context, object? content)
        {
            var options = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                WriteIndented = true
            };

            byte[] buffer = JsonSerializer.SerializeToUtf8Bytes(content, options);
            context.Response.ContentType = "application/json";
            context.Response.ContentLength64 = buffer.Length;
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
        }

        private void RespondWithText(HttpListenerContext context, string content)
        {
            byte[] buffer = System.Text.Encoding.UTF8.GetBytes(content);
            context.Response.ContentType = "text/plain";
            context.Response.ContentLength64 = buffer.Length;
            context.Response.OutputStream.Write(buffer, 0, buffer.Length);
            context.Response.OutputStream.Close();
        }
    }
}
