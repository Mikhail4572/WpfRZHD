using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using WpfRZHD.Services;
using WpfRZHD.Classes;
using System.Windows;
using WpfRZHD.Models;

namespace WpfRZHD.ViewModels;

public class AdminViewModel : INotifyPropertyChanged
{
    public int NumberOfAvailableSeats
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(NumberOfAvailableSeats));
        }
    }

    public string TicketPriceStr
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(TicketPriceStr));
        }
    }

    public DateTime DepartureSelectedDate
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(DepartureSelectedDate));
        }
    } = DateTime.Now;

    public DateTime ArrivalSelectedDate
    {

        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(ArrivalSelectedDate));
        }
    } = DateTime.Now.AddDays(1);

    public int ArrivalMinute
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(ArrivalMinute));
        }
    }

    public int ArrivalHour
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(ArrivalHour));
        }
    }

    public int DepartureMinute
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(DepartureMinute));
        }
    }

    public int DepartureHour
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(DepartureHour));
        }
    }

    public Schedule AddSchedule
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(AddSchedule));
        }
    } = new();

    public Station SelectedDepartureStation
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(SelectedDepartureStation));
        }
    }

    public Station SelectedArrivalStation
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(SelectedArrivalStation));
        }
    }

    public ObservableCollection<int> Hours { get; set; }
    public ObservableCollection<int> Minutes { get; set; }
    public ObservableCollection<Station> Stations { get; set; }

    public AdminViewModel(List<Station> stations) 
    {
        Stations = [.. stations];
        
        Hours = [.. Enumerable.Range(0, 25)];
        Minutes = [.. Enumerable.Range(0, 61)];
    }

    public ICommand AddScheduleCommand => new RelayCommand(async _ =>
    {
        DateTime departureDate = new(DepartureSelectedDate.Year, DepartureSelectedDate.Month, DepartureSelectedDate.Day,
            DepartureHour, DepartureMinute, 0);

        DateTime arrivalDate = new(ArrivalSelectedDate.Year, ArrivalSelectedDate.Month, ArrivalSelectedDate.Day,
            ArrivalHour, ArrivalMinute, 0);

        if (departureDate > arrivalDate)
        {
            MessageBox.Show("дата отправления не может быть больше чем дата прибытия");
            return;
        }

        if(SelectedDepartureStation is null)
        {
            MessageBox.Show("заполните станцию отправления");
            return;
        }

        if(SelectedArrivalStation is null)
        {
            MessageBox.Show("заполните станцию прибытия");
            return;
        }

        if(SelectedDepartureStation.Id == SelectedArrivalStation.Id)
        {
            MessageBox.Show("город назначения должен отличаться от города отправления");
            return;
        }

        if(!decimal.TryParse(TicketPriceStr.Replace(".", ","), out var ticketPrice))
        {
            MessageBox.Show("введите цену");
            return;
        }

        if(NumberOfAvailableSeats <= 0)
        {
            MessageBox.Show("введите кол-во свободных мест");
            return;
        }

        AddSchedule.DepartureStationId = SelectedDepartureStation.Id;
        AddSchedule.ArrivalStationId = SelectedArrivalStation.Id;
        AddSchedule.TicketPrice = ticketPrice;
        AddSchedule.ArrivalDateTime = arrivalDate;
        AddSchedule.DepartureDateTime = departureDate;
        AddSchedule.NumberOfAvailableSeats = NumberOfAvailableSeats;
        AddSchedule.Id = 0;

        try
        {
            var res = await ConnToApi.AddSchedules(AddSchedule);
            MessageBox.Show(res);

            ResetForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    });

    private void ResetForm()
    {
        AddSchedule = new();
        SelectedDepartureStation = null;
        SelectedArrivalStation = null;
        TicketPriceStr = null;
        DepartureSelectedDate = DateTime.Now;
        ArrivalSelectedDate = DateTime.Now.AddDays(1);
        NumberOfAvailableSeats = 0;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
