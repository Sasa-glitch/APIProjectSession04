using Assignment04.DTOs.ExternalDTOs;
using Assignment04.Services.Interface;
using Assignment04.Settings;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;

namespace Assignment04.Services.Class
{
    public class HolidayService(HttpClient httpClient, IOptions<HolidayApiSettings> options, ILogger<HolidayService> logger) : IHolidayService
    {
        public async Task<bool> IsPublicHolidayAsync(DateOnly date, CancellationToken ct = default)
        {
            try
            {
                var response = await httpClient.GetAsync($"/api/v4/Holidays/{options.Value.CountryCode}/{date.Year}");

                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("Holidays API returns status code of {statusCode} - Booking allowed", (int)response.StatusCode);
                    return false;
                }

                response.EnsureSuccessStatusCode();

                var holidays = await response.Content.ReadFromJsonAsync<List<PublicHolidayDTO>>(ct) ?? [];
                if(holidays.Count == 0)
                {
                    logger.LogWarning("Couldn't read from the holidays json or there are no holidays - booking allowed");
                    return false;
                }

                return holidays.Any(x => x.Date == date && (x.HolidayTypes?.Contains("Public") ?? true));
            }
            catch(Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                logger.LogWarning(ex, "Holiday API is unavailable but booking was allowed");
                return false;
            }

        }
    }
}
