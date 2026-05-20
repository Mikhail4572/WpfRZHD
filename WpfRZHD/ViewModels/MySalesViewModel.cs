using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using WpfRZHD.Models;

namespace WpfRZHD.ViewModels;

public class MySalesViewModel : INotifyPropertyChanged
{
    public Visibility MessageVisibility
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(MessageVisibility));
        }
    } = Visibility.Hidden;

    public ObservableCollection<UserSchedule> UserSchedules { get; set; }

    public MySalesViewModel(List<UserSchedule>? userSchedules)
    {
        UserSchedules = [.. userSchedules ?? []];
        MessageVisibility = userSchedules is null ? Visibility.Visible : Visibility.Hidden;
    }
    
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

}
