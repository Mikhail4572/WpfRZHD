using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WpfRZHD.Models;

public class User
{
    [Key]
    [JsonPropertyName("login")]
    public string Login { get; set; }

    [JsonPropertyName("password")]
    public string Password { get; set; }

    [JsonPropertyName("role")]
    public string Role { get; set; }
}
