using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace WpfRZHD.Models;

public class Schedule
{
    [Key]
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("departureStation")]
    public int DepartureStationId { get; set; }

    [JsonPropertyName("arrivalStation")]
    public int ArrivalStationId { get; set; }

    [JsonPropertyName("departureDateTime")]
    public DateTime DepartureDateTime { get; set; }

    [JsonPropertyName("arrivalDateTime")]
    public DateTime ArrivalDateTime { get; set; }

    [JsonPropertyName("numberOfAvailableSeats")]
    public int NumberOfAvailableSeats { get; set; }

    [JsonPropertyName("ticketPrice")]
    public decimal TicketPrice { get; set; }

    [JsonIgnore]
    public Station ArrivalStation { get; set; }

    [JsonIgnore]
    public Station DepartureStation { get; set; }

    [JsonIgnore]
    public Schedule? ReturnSchedule { get; set; }

    [JsonIgnore]
    public string DepartureDateTimeFormat => $"{DepartureDateTime:dd.MM.yyyy HH:mm:ss}";

    [JsonIgnore]
    public string ArrivalDateTimeFormat => $"{ArrivalDateTime:dd.MM.yyyy HH:mm:ss}";

    [JsonIgnore]
    public decimal TotalPrice => ReturnSchedule is null ? TicketPrice : ReturnSchedule.TotalPrice + TicketPrice;

    // время в пути
    [JsonIgnore]
    public string TravelTime
    {
        get
        {
            var res = ArrivalDateTime - DepartureDateTime;
            return $"{res.Days}д {res.Hours}ч {res.Minutes}м";
        }
    }

}
