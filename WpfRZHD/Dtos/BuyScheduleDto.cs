using System.Text.Json.Serialization;
using WpfRZHD.Models;

namespace WpfRZHD.Dtos;

public class BuyScheduleDto
{
    [JsonPropertyName("buySchedule")]
    public List<Schedule> BuySchedules { get; set; }

    [JsonPropertyName("login")]
    public string Login { get; set; }
}
