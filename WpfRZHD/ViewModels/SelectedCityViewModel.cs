using System.Collections.ObjectModel;
using System.ComponentModel;
using WpfRZHD.View.Windows;

namespace WpfRZHD.ViewModels;

public class SelectedCityViewModel : INotifyPropertyChanged
{
    public ObservableCollection<string> Stations { get; set; }
  
    private string _parameter;

    public string SelectedStation
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(SelectedStation));

            var datacontextOwner = App.Current.Windows.OfType<UserWindow>().FirstOrDefault()?.DataContext as UserViewModel;

            if (_parameter == "From")
                datacontextOwner?.FromCity = SelectedStation;

            else
                datacontextOwner?.ToCity = SelectedStation;

            App.Current.Windows.OfType<SelectedCityWindow>().FirstOrDefault()?.Close();
        }
    }

    public SelectedCityViewModel(List<string> stations, string parameter)
    {
        Stations = [.. stations];
        _parameter = parameter;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
