using System.ComponentModel;
using System.Windows.Input;
using WpfRZHD.View.Windows;
using WpfRZHD.Services;
using WpfRZHD.Classes;
using System.Windows;
using WpfRZHD.Models;

namespace WpfRZHD.ViewModels;

public class RegViewModel : INotifyPropertyChanged
{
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

    public ICommand RegCommand => new RelayCommand(async _ =>
    {
        if(string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            return;

        try
        {
            if (await ConnToApi.AddUserAsync(Login, Password) is User user
            && App.Current.Windows.OfType<AuthWindow>().FirstOrDefault() is AuthWindow current_window)
            {
                CurrentUser.CurrentAccount = user;

                var schedules = (await ConnToApi.GetSchedulesAsync()).OrderBy(x => x.DepartureDateTime).ToList();

                UserWindow userWindow = new()
                {
                    DataContext = new UserViewModel(schedules)
                };
                userWindow.Show();

                current_window.Close();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    });

    public RegViewModel() { }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
