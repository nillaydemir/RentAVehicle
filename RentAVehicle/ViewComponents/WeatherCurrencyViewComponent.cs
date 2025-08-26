using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Microsoft.Extensions.Caching.Memory;
using System;
using RentAVehicle.Models;
public class WeatherCurrencyViewComponent : ViewComponent
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    public WeatherCurrencyViewComponent(IHttpClientFactory httpClientFactory, IMemoryCache cache)
    {
        _httpClientFactory = httpClientFactory;
        _cache = cache;
    }
    public async Task<IViewComponentResult> InvokeAsync()
    {


        // 5 dakika cache kontrolü
        if (!_cache.TryGetValue("WeatherCurrencyData", out WeatherCurrencyModel data))
        {
            Console.WriteLine($"API çağrısı yapıldı: {DateTime.Now}");
            data = new WeatherCurrencyModel();
            var client = _httpClientFactory.CreateClient();

            //  Hava durumu 
            string weatherApiKey = "APIKEY";  // SADECE KEY
            string city = "Istanbul";
            var weatherResponse = await client.GetStringAsync(
                $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={weatherApiKey}&units=metric&lang=tr");
            dynamic weatherJson = JsonConvert.DeserializeObject(weatherResponse);
            data.Temperature = weatherJson.main.temp + " °C";
            data.Weather = weatherJson.weather[0].description;

            //  Döviz kuru 
            var currencyResponseUSD = await client.GetStringAsync(
            "https://open.er-api.com/v6/latest/USD");
            dynamic currencyJsonUSD = JsonConvert.DeserializeObject(currencyResponseUSD);
            data.UsdTry = currencyJsonUSD.rates.TRY;
            var currencyResponseEUR = await client.GetStringAsync(
            "https://open.er-api.com/v6/latest/EUR");
            dynamic currencyJsonEUR = JsonConvert.DeserializeObject(currencyResponseEUR);
            data.EurTry = currencyJsonEUR.rates.TRY;

            // 5 dakika cache
            _cache.Set("WeatherCurrencyData", data, TimeSpan.FromMinutes(5));
        }

        return View(data);
    }
}

