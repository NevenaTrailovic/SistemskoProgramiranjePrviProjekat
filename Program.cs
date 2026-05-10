using PrviProjekat.Configuration;
using PrviProjekat.Infrastructure;
using PrviProjekat.Infrastructure.Cache;
using PrviProjekat.Web;

var settings = new AppSettings();
var cache = new CacheManager(300); 
var weatherService = new WeatherServiceImpl(settings);

var server = new WebServer(settings, weatherService, cache);
server.Start();
