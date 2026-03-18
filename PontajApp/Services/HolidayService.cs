using Newtonsoft.Json;
using PontajApp.Models;

namespace PontajApp.Services;

public class HolidayService
{
    private readonly HttpClient _httpClient;
    private const string ApiUrl = "https://date.nager.at/api/v3/PublicHolidays/{0}/RO";

    public HolidayService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<HolidayApiResponse>> GetSarbatoriAsync(int year)
    {
        try
        {
            var url = string.Format(ApiUrl, year);
            var response = await _httpClient.GetStringAsync(url);
            var holidays = JsonConvert.DeserializeObject<List<HolidayApiResponse>>(response);
            return holidays ?? new List<HolidayApiResponse>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Eroare API sarbatori: {ex.Message}");
            return GetSarbatoriOffline(year);
        }
    }

    // Fallback offline
    private List<HolidayApiResponse> GetSarbatoriOffline(int year) =>
        new()
        {
            new() { DateString = $"{year}-01-01", LocalName = "Anul Nou", Name = "New Year's Day" },
            new() { DateString = $"{year}-01-02", LocalName = "A doua zi de Anul Nou", Name = "New Year's Day" },
            new() { DateString = $"{year}-01-24", LocalName = "Ziua Unirii", Name = "Unification Day" },
            new() { DateString = $"{year}-05-01", LocalName = "Ziua Muncii", Name = "Labour Day" },
            new() { DateString = $"{year}-06-01", LocalName = "Ziua Copilului", Name = "Children's Day" },
            new() { DateString = $"{year}-08-15", LocalName = "Adormirea Maicii Domnului", Name = "Assumption of Mary" },
            new() { DateString = $"{year}-11-30", LocalName = "Sfântul Andrei", Name = "Saint Andrew's Day" },
            new() { DateString = $"{year}-12-01", LocalName = "Ziua Națională", Name = "National Day" },
            new() { DateString = $"{year}-12-25", LocalName = "Crăciunul", Name = "Christmas Day" },
            new() { DateString = $"{year}-12-26", LocalName = "A doua zi de Crăciun", Name = "Saint Stephen's Day" },
        };
}