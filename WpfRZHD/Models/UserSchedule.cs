using System.Text.Json.Serialization;

namespace WpfRZHD.Models;

public class UserSchedule
{
    [JsonPropertyName("loginUser")]
    public string LoginUser { get; set; }

    [JsonPropertyName("idSchedule")]
    public int IdSchedule { get; set; }

    [JsonPropertyName("dateOfPurchase")]
    public DateOnly DateOfPurchase { get; set; }

    [JsonIgnore]
    public Schedule CurrentSchedule { get; set; }
}
