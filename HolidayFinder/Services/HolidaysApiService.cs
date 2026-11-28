using System.Net.Http.Json;
using HolidayFinder.Models;

namespace HolidayFinder.Services;

public class HolidaysApiService : IHolidaysApiService
{
    private readonly HttpClient _httpClient;

    public HolidaysApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<HolidayModel>> GetHolidaysAsync(
        string countryCode, int year)
    {
        string url =
            $"api/v3/PublicHolidays/{year}/{Uri.EscapeDataString(countryCode)}";

        var holidays =
            await _httpClient.GetFromJsonAsync<List<HolidayModel>>(url);

        return holidays ?? new List<HolidayModel>();
    }
}