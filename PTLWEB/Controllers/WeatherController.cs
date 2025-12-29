using Microsoft.AspNetCore.Mvc;
using PTLWEB.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

public class WeatherController : Controller
{
    private readonly HttpClient _httpClient;

    public WeatherController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IActionResult> Index()
    {
        var forecasts = await _httpClient.GetFromJsonAsync<List<WeatherForecast>>("https://localhost:7244/WeatherForecast/Get");
        return View(forecasts);
    }
}
