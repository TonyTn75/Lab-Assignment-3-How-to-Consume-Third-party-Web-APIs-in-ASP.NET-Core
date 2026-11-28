using HolidayFinder.Models;

namespace HolidayFinder.Services;

public interface IHolidaysApiService
{
    Task<List<HolidayModel>> GetHolidaysAsync(string countryCode, int year);
}