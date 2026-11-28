using HolidayFinder.Models;
using HolidayFinder.Services;
using Microsoft.AspNetCore.Mvc;

namespace HolidayFinder.Controllers;

public class HomeController : Controller
{
    private readonly IHolidaysApiService _holidaysApiService;

    public HomeController(IHolidaysApiService holidaysApiService)
    {
        _holidaysApiService = holidaysApiService;
    }

    public IActionResult Index(string? countryCode, int? year)
    {
        ViewBag.CountryCode = countryCode;
        ViewBag.Year = year;

        return View(new List<HolidayModel>());
    }

    // Part I: Submit the form and return a page containing the results
    [HttpGet]
    public async Task<IActionResult> Search(string countryCode, int year)
    {
        ViewBag.CountryCode = countryCode;
        ViewBag.Year = year;

        try
        {
            var holidays = await _holidaysApiService
                .GetHolidaysAsync(countryCode, year);

            return View("Index", holidays);
        }
        catch (HttpRequestException)
        {
            ViewBag.ErrorMessage =
                "Could not retrieve holidays. Check the country code and try again.";

            return View("Index", new List<HolidayModel>());
        }
    }

    // Part II: Display the Ajax page
    public IActionResult Ajax()
    {
        return View();
    }

    // Part II: Return holiday data as JSON for JavaScript
    [HttpGet]
    public async Task<IActionResult> GetHolidays(string countryCode, int year)
    {
        try
        {
            var holidays = await _holidaysApiService
                .GetHolidaysAsync(countryCode, year);

            return Json(holidays);
        }
        catch (HttpRequestException)
        {
            return BadRequest(new
            {
                message = "Could not retrieve holidays. Check the country code and try again."
            });
        }
    }
}