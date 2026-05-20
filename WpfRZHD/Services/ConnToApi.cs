using System.Net.Http.Json;
using System.Text.Json;
using WpfRZHD.Classes;
using System.Net.Http;
using WpfRZHD.Models;
using WpfRZHD.Dtos;

namespace WpfRZHD.Services;

public static class ConnToApi
{
    private static readonly HttpClient _httpClient;
    private static readonly string _baseUrl = "https://localhost:7275/api";

    static ConnToApi()
    {
        _httpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };
    }

    public static async Task<List<Station>> GetStations()
    {
        var response = await _httpClient.GetAsync(_baseUrl + $"/Schedule/getStations");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var stations = JsonSerializer.Deserialize<List<Station>>(json) ?? throw new ArgumentNullException("json is null");

        return stations;
    }

    public static async Task<string> AddSchedules(Schedule schedule)
    {
        var response = await _httpClient.PostAsJsonAsync(_baseUrl + $"/Schedule/addSchedules", schedule);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }

    public static async Task<List<UserSchedule>> GetMySales()
    {
        var response = await _httpClient.GetAsync(_baseUrl + $"/UserSchedule/getMySales?login={CurrentUser.CurrentAccount.Login}");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var responseMySales = JsonSerializer.Deserialize<List<ResponseMySales>>(json) ?? [];

        var mySales = responseMySales.Select(x => new UserSchedule
        {
            LoginUser = x.Sale.LoginUser,
            IdSchedule = x.Sale.IdSchedule,
            CurrentSchedule = new()
            {
                Id = x.CurrentSchedule.Id,
                DepartureStationId = x.CurrentSchedule.DepartureStationId,
                ArrivalStationId = x.CurrentSchedule.ArrivalStationId,
                DepartureDateTime = x.CurrentSchedule.DepartureDateTime,
                ArrivalDateTime = x.CurrentSchedule.ArrivalDateTime,
                NumberOfAvailableSeats = x.CurrentSchedule.NumberOfAvailableSeats,
                TicketPrice = x.CurrentSchedule.TicketPrice,
                ArrivalStation = x.ArrivalStation,
                DepartureStation = x.DepartureStation
            },
            DateOfPurchase = x.Sale.DateOfPurchase,
        }).ToList();

        return mySales;
    }

    public static async Task<string> BuyTicketAsync(Schedule buySchedule)
    {
        BuyScheduleDto buyScheduleDto;

        if (buySchedule.ReturnSchedule is null)
        {
            buyScheduleDto = new()
            {
                BuySchedules = [buySchedule],
                Login = CurrentUser.CurrentAccount.Login
            };
        }

        else
        {
            buyScheduleDto = new()
            {
                BuySchedules = [buySchedule, buySchedule.ReturnSchedule],
                Login = CurrentUser.CurrentAccount.Login
            };
        }

        var response = await _httpClient.PostAsJsonAsync(_baseUrl + "/Schedule/buySchedules", buyScheduleDto);
        if (!response.IsSuccessStatusCode) 
            throw new Exception(await response.Content.ReadAsStringAsync());
        
        return await response.Content.ReadAsStringAsync();
    }

    public static async Task<User> AddUserAsync(string login, string password)
    {
        var reg = new
        {
            login,
            password
        };

        var response = await _httpClient.PostAsJsonAsync(_baseUrl + "/User/reg", reg);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync());

        var json = await response.Content.ReadAsStringAsync();

        User user = JsonSerializer.Deserialize<User>(json) ?? throw new ArgumentNullException();

        return user;
    }

    public static async Task<User> GetUserAsync(string login, string password)
    {
        var auth = new
        {
            login,
            password
        };

        var response = await _httpClient.PostAsJsonAsync(_baseUrl + "/User/auth", auth);

        if (!response.IsSuccessStatusCode)
            throw new Exception(await response.Content.ReadAsStringAsync());

        var json = await response.Content.ReadAsStringAsync();

        User user = JsonSerializer.Deserialize<User>(json) ?? throw new ArgumentNullException();

        return user;
    }

    public static async Task<List<Schedule>> GetSchedulesAsync()
    {
        var response = await _httpClient.GetAsync(_baseUrl + "/Schedule/getSchedules");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var schedulesDto = JsonSerializer.Deserialize<List<ScheduleDto>>(json) ?? throw new ArgumentNullException();

        var schedules = schedulesDto.Select(x => new Schedule
        {
            Id = x.Schedule.Id,
            DepartureStationId = x.Schedule.DepartureStationId,
            ArrivalStationId = x.Schedule.ArrivalStationId,
            DepartureDateTime = x.Schedule.DepartureDateTime,
            ArrivalDateTime = x.Schedule.ArrivalDateTime,
            NumberOfAvailableSeats = x.Schedule.NumberOfAvailableSeats,
            TicketPrice = x.Schedule.TicketPrice,
            ArrivalStation = x.ArrivalStation,
            DepartureStation = x.DepartureStation
        }).ToList();

        return schedules;
    }

    public static async Task<Passport?> GetPassportAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentUser.CurrentAccount.Login))
            return null;

        try
        {
            var response = await _httpClient.GetAsync(_baseUrl + $"/User/passportData?login={CurrentUser.CurrentAccount.Login}");

            var json = await response.Content.ReadAsStringAsync();

            var passport = JsonSerializer.Deserialize<Passport>(json);

            return passport;
        }
        catch
        {
            return null;
        }
    }

    public static async Task UpdatePassportData(Passport passport)
    {
        var response = await _httpClient.PatchAsJsonAsync(_baseUrl + "/User/updatePassportData", passport);

        response.EnsureSuccessStatusCode();
    }

    public static async Task<Passport> AddPassportAsync(Passport passport)
    {
        var response = await _httpClient.PostAsJsonAsync(_baseUrl + "/User/addPassportData", passport);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var return_passport = JsonSerializer.Deserialize<Passport>(json) ?? throw new ArgumentNullException();

        return return_passport;
    }
}
