using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PontajApp.Models;
using PontajApp.Services;
using PontajApp.Views;

namespace PontajApp.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] private string utilizator = "admin";
    [ObservableProperty] private string parola = string.Empty;
    [ObservableProperty] private string eroareLogin = string.Empty;
    [ObservableProperty] private List<Angajat> angajati = new();
    [ObservableProperty] private Angajat? angajatSelectat;

    public LoginViewModel(DatabaseService db)
    {
        _db = db;
        Title = "Pontaj - Login";
    }

    public async Task LoadAngajatiAsync()
    {
        Angajati = await _db.GetAngajatiAsync();
        if (Angajati.Any())
            AngajatSelectat = Angajati.First();
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Utilizator))
        {
            EroareLogin = "Introduceti utilizatorul!";
            return;
        }

        IsBusy = true;
        EroareLogin = string.Empty;

        await Task.Delay(500); // Simulare autentificare

        // Autentificare simpla pentru proiect
        if (Utilizator == "admin" || AngajatSelectat != null)
        {
            Preferences.Set("AngajatId", AngajatSelectat?.Id ?? 0);
            Preferences.Set("AngajatNume", AngajatSelectat?.NumeComplet ?? "Administrator");
            Preferences.Set("IsLoggedIn", true);

            await Shell.Current.GoToAsync(nameof(DashboardPage));
        }
        else
        {
            EroareLogin = "Date de autentificare incorecte!";
        }

        IsBusy = false;
    }
}