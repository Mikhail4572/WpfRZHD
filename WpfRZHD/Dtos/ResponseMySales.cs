using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using WpfRZHD.Models;

namespace WpfRZHD.Dtos;

public class ResponseMySales
{
    [JsonPropertyName("sale")]
    public UserSchedule Sale { get; set; }

    [JsonPropertyName("schedule")]
    public Schedule CurrentSchedule { get; set; }

    [JsonPropertyName("arrivalStation")]
    public Station ArrivalStation { get; set; }

    [JsonPropertyName("departureStation")]
    public Station DepartureStation { get; set; }

}
