using System.ComponentModel;
using System.Windows.Input;
using WpfRZHD.Services;
using WpfRZHD.Classes;
using System.Windows;
using WpfRZHD.Models;

namespace WpfRZHD.ViewModels;

public class PassportViewModel : INotifyPropertyChanged
{
    private bool NoPassport = true;

    public Visibility SaveButtonVisibility
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(SaveButtonVisibility));
        }
    } = Visibility.Collapsed;

    public Visibility EditButtonVisibility
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(EditButtonVisibility));
        }
    } = Visibility.Visible;

    public Passport Passport 
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(Passport));
        }
    }

    public bool IsEdit
    {
        get => field;
        set
        {
            field = value;
            OnPropertyChanged(nameof(IsEdit));
        }
    }

    public ICommand EditModeCommand => new RelayCommand(_ => 
    {
        //скрываем кнопку изменения
        EditButtonVisibility = Visibility.Collapsed;
        //показываем кнопку сохранения
        SaveButtonVisibility = Visibility.Visible;
        IsEdit = true;
    });

    public ICommand SaveEditCommand => new RelayCommand(async _ =>
    {
        IsEdit = false;
        //показываем кнопку изменения
        EditButtonVisibility = Visibility.Visible;
        //скрываем кнопку сохранения
        SaveButtonVisibility = Visibility.Collapsed;
        Passport.Login = CurrentUser.CurrentAccount.Login;

        if (Passport.IsVoid())
            return;

        try
        {
            var task = NoPassport ? ConnToApi.AddPassportAsync(Passport) : ConnToApi.UpdatePassportData(Passport);
            await task;
            NoPassport = false;
        }
        catch (Exception ex) 
        {
            MessageBox.Show(ex.Message);
            Passport.Clear();
        }
    });

    public PassportViewModel(Passport? passport)
    {
        NoPassport = passport is null;
        Passport = passport ?? new();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
