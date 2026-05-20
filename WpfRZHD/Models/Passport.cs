using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace WpfRZHD.Models;

public class Passport : INotifyPropertyChanged
{
    [Key]
    [JsonPropertyName("id")]
    public int Id 
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Id));
        }
    }

    [JsonPropertyName("login")]
    public string Login
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Login));
        }
    }

    [JsonPropertyName("passportSeries")]
    public string PassportSeries
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(PassportSeries));
        }
    }

    [JsonPropertyName("passportNumber")]
    public string PassportNumber
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(PassportNumber));
        }
    }

    [JsonPropertyName("firstName")]
    public string FirstName
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(FirstName));
        }
    }

    [JsonPropertyName("lastName")]
    public string LastName
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(LastName));
        }
    }

    [JsonPropertyName("middleName")]
    public string MiddleName
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(MiddleName));
        }
    } = "";

    public bool IsVoid() =>
        string.IsNullOrWhiteSpace(LastName) || string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(MiddleName) ||
        string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(PassportSeries) || string.IsNullOrWhiteSpace(PassportNumber);

    public void Clear()
    {
        LastName = string.Empty;
        FirstName = string.Empty;
        MiddleName = string.Empty;
        Login = string.Empty;
        PassportSeries = string.Empty;
        PassportNumber = string.Empty;
    }

    public override string ToString() =>
        string.Join(" ", LastName, FirstName, MiddleName);

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

}
