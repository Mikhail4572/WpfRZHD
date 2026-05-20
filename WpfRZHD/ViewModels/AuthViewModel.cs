using System.Windows.Controls;
using System.ComponentModel;
using WpfRZHD.View.Windows;
using System.Windows.Input;
using WpfRZHD.View.Pages;
using WpfRZHD.Services;
using WpfRZHD.Classes;
using System.Windows;

namespace WpfRZHD.ViewModels;

public class AuthViewModel : INotifyPropertyChanged
{
    public string BtBackContent => "<";

    public Page FrContent
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(FrContent));
        }
    }

    public Visibility BtCloseVisibility
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(BtCloseVisibility));
        }
    } = Visibility.Collapsed;

    public string Login
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Login));
        }
    }

    public string Password
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Password));
        }
    }

    public AuthViewModel() { }

    public ICommand AuthCommand => new RelayCommand(async _ =>
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            return;

        try
        {
            var user = await ConnToApi.GetUserAsync(Login, Password);
            CurrentUser.CurrentAccount = user;

            var current_window = App.Current.Windows.OfType<AuthWindow>().FirstOrDefault();

            if (current_window == null)
            {
                App.Current.Shutdown();
                return;
            }

            Window open_window;

            if (user.Role == "admin")
            {
                var stations = await ConnToApi.GetStations();

                open_window = new AdminMainWindow()
                {
                    DataContext = new AdminViewModel(stations),
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                };
            }

            else
            {
                var schedules = (await ConnToApi.GetSchedulesAsync()).OrderBy(x => x.DepartureDateTime).ToList();

                open_window = new UserWindow()
                {
                    DataContext = new UserViewModel(schedules)
                };
            }

            open_window.Show();

            current_window.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    });

    public ICommand ToRegPage => new RelayCommand(_ =>
    {
        FrContent = null;
        FrContent = new RegPage();
        BtCloseVisibility = Visibility.Visible;
    });

    public ICommand ClosePage => new RelayCommand(_ =>
    {
        BtCloseVisibility = Visibility.Collapsed;
        FrContent = null;
    });

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

}