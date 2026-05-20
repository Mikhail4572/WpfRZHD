using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfRZHD.Classes;
using WpfRZHD.Models;
using WpfRZHD.Services;
using WpfRZHD.View.Pages;
using WpfRZHD.View.Windows;

namespace WpfRZHD.ViewModels;

public class UserViewModel : INotifyPropertyChanged
{
    public string BtBackContent => "<";

    public string Login => "Логин: " + CurrentUser.CurrentAccount.Login;

    public Schedule SelecredSchedule
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(SelecredSchedule));
        }
    }

    public string FromCity
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(FromCity));
        }
    }

    public string ToCity
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(ToCity));
        }
    }

    public bool IsTwoWay
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(IsTwoWay));
        }
    } = false;

    public DateTime ReturnDate
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(ReturnDate));
        }
    } = DateTime.Now.AddDays(7);

    public DateTime DepartureDate
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(DepartureDate));
        }
    } = DateTime.Now;

    public Visibility BtCloseVisibility
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(BtCloseVisibility));
        }
    } = Visibility.Collapsed;

    public Page FrContent
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(FrContent));
        }
    }

    private ObservableCollection<Schedule> _schedules { get; set; }

    public ObservableCollection<Schedule> SchedulesFilter { get; set; }

    public ICommand BuyTicketCommand => new RelayCommand(async p =>
    {
        if (p is not Schedule schedule)
            return;

        try
        {
            MessageBox.Show(await ConnToApi.BuyTicketAsync(schedule));
            ResetFilter();
        }
        catch (Exception ex) 
        {
            MessageBox.Show(ex.Message);
        }
    });

    public ICommand OpenSelectedCityWindow => new RelayCommand(p =>
    {
        var way = p.ToString();

        if (string.IsNullOrWhiteSpace(way))
            return;

        UserWindow owner = App.Current.Windows.OfType<UserWindow>().First();

        List<string> cities = way == "From" ?
            [.. _schedules.Select(x => x.DepartureStation.Name).Distinct()] 
            : [.. _schedules.Select(x => x.ArrivalStation.Name).Distinct()];

        SelectedCityWindow selectedCityWindow = new()
        {
            Owner = owner,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            DataContext = new SelectedCityViewModel(cities, way)
        };

        selectedCityWindow.ShowDialog();
    });

    private void ResetFilter()
    {
        SchedulesFilter.Clear();
        FromCity = null;
        ToCity = null;
        ReturnDate = DateTime.Now.AddDays(7);
        DepartureDate = DateTime.Now;
        IsTwoWay = false;

        foreach (var item in _schedules)
            SchedulesFilter.Add(item);
    }

    public ICommand ResetFilterCommand => new RelayCommand(_ => ResetFilter());

    public ICommand SearchCommand => new RelayCommand(_ =>
    {
        if (!IsTwoWay && DepartureDate.Date > ReturnDate.Date)
        {
            MessageBox.Show("дата отправления не может быть больше даты возвращения");
            return;
        }
        if (IsTwoWay && DepartureDate.Date < DateTime.Now.Date)
        {
            MessageBox.Show("дата отправления не может быть меньше текущей");
            return;
        }
        if (string.IsNullOrWhiteSpace(FromCity))
        {
            MessageBox.Show("выберите город откуда планируете начать путь");
            return;
        }
        if (string.IsNullOrWhiteSpace(ToCity))
        {
            MessageBox.Show("выберите город куда планируете приехать");
            return;
        }
        if (FromCity == ToCity)
        {
            MessageBox.Show("начало и конец не могут совпадать");
            return;
        }

        SchedulesFilter.Clear();
        List<Schedule>? search = null;

        if (IsTwoWay)
        {
            // с отправлением в нужную дату
            var test1 = _schedules.Where(x => x.DepartureDateTime.Date == DepartureDate.Date
                && x.ArrivalStation.Name == ToCity && x.DepartureStation.Name == FromCity).OrderBy(x => x.TicketPrice).ToList();

            // с возвращением в нужную дату
            var test2 = _schedules.Where(x => x.ArrivalDateTime.Date == ReturnDate.Date
                && x.ArrivalStation.Name == FromCity && x.DepartureStation.Name == ToCity).OrderBy(x => x.TicketPrice).ToList();

            if (test1.Count == 0 || test2.Count == 0)
            {
                MessageBox.Show("не найдено");
                return;
            }

            search = [];

            for (int i = 0; i < test1.Count; i++)
            {
                for (int j = 0; j < test2.Count; j++)
                {

                    Schedule item = new()
                    {
                        Id = test1[i].Id,
                        DepartureStationId = test1[i].DepartureStationId,
                        ArrivalStationId = test1[i].ArrivalStationId,
                        DepartureDateTime = test1[i].DepartureDateTime,
                        ArrivalDateTime = test1[i].ArrivalDateTime,
                        NumberOfAvailableSeats = test1[i].NumberOfAvailableSeats,
                        TicketPrice = test1[i].TicketPrice,
                        ArrivalStation = test1[i].ArrivalStation,
                        DepartureStation = test1[i].DepartureStation,
                        ReturnSchedule = test2[j]
                    };

                    search.Add(item);
                }
            }
        }
        else
        {
            search = [.. _schedules.Where(x => x.DepartureDateTime.Date == DepartureDate.Date
            && x.ArrivalStation.Name == ToCity && x.DepartureStation.Name == FromCity)];

            foreach (var item in search)
                item.ReturnSchedule = null;
        }

        foreach (var item in search)
                SchedulesFilter.Add(item);
    });

    // на страницу паспортных данных
    public ICommand ToPassportDataPage => new RelayCommand(async _ =>
    {
        FrContent = null;

        BtCloseVisibility = Visibility.Visible;

        PassportDataPage page = new();

        var passport = await ConnToApi.GetPassportAsync();

        page.DataContext = new PassportViewModel(passport);

        FrContent = page;
    });

    public ICommand ToMySalesPageCommand => new RelayCommand(async _ =>
    {
        FrContent = null;

        BtCloseVisibility = Visibility.Visible;

        List<UserSchedule>? userSchedules = null;

        try
        {
            userSchedules = await ConnToApi.GetMySales();
        }
        catch {}

        FrContent = new MySalesPage()
        {
            DataContext = new MySalesViewModel(userSchedules)
        };
    });

    public ICommand ClosePage => new RelayCommand(_ =>
    {
        BtCloseVisibility = Visibility.Collapsed;
        FrContent = null;
    });

    public UserViewModel(List<Schedule> schedules)
    {
        _schedules = [.. schedules];
        SchedulesFilter = [.. schedules];
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

}
