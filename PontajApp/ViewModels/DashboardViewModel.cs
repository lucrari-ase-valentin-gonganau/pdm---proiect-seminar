using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PontajApp.Services;
using PontajApp.Views;

namespace PontajApp.ViewModels;

public partial class DashboardViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] private string numeAngajat = string.Empty;
    [ObservableProperty] private int totalAngajati;
    [ObservableProperty] private int pontajeAzi;
    [ObservableProperty] private double oreMedieLuna;
    [ObservableProperty] private string statusPontajAzi = "Neînregistrat";
    [ObservableProperty] private Color statusCuloare = Colors.OrangeRed;
    [ObservableProperty] private string dataOraText = string.Empty;

    private System.Timers.Timer? _timer;

    public DashboardViewModel(DatabaseService db)
    {
        _db = db;
        Title = "Dashboard";
    }

    public async Task LoadDataAsync()
    {
        IsBusy = true;
        NumeAngajat = Preferences.Get("AngajatNume", "Utilizator");

        var angajati = await _db.GetAngajatiAsync();
        TotalAngajati = angajati.Count;

        var pontajeAziList = (await _db.GetPontajePentruLunaAsync(DateTime.Today.Month, DateTime.Today.Year))
            .Where(p => p.Data.Date == DateTime.Today).ToList();
        PontajeAzi = pontajeAziList.Count;

        var angajatId = Preferences.Get("AngajatId", 0);
        var pontajAzi = await _db.GetPontajZiAngajatAsync(angajatId, DateTime.Today);
        if (pontajAzi != null)
        {
            StatusPontajAzi = $"Prezent ({pontajAzi.OraIntrare:hh\\:mm} - {pontajAzi.OraIesire:hh\\:mm})";
            StatusCuloare = Colors.Green;
        }
        else
        {
            StatusPontajAzi = "Neînregistrat astăzi";
            StatusCuloare = Colors.OrangeRed;
        }

        // Ore medii luna curenta
        var pontajeLuna = await _db.GetPontajePentruLunaAsync(DateTime.Today.Month, DateTime.Today.Year);
        OreMedieLuna = pontajeLuna.Any() ? Math.Round(pontajeLuna.Average(p => p.OreTotal), 1) : 0;

        StartTimer();
        IsBusy = false;
    }

    private void StartTimer()
    {
        _timer?.Dispose();
        _timer = new System.Timers.Timer(1000);
        _timer.Elapsed += (s, e) =>
        {
            MainThread.BeginInvokeOnMainThread(() =>
                DataOraText = DateTime.Now.ToString("dddd, dd MMMM yyyy  HH:mm:ss"));
        };
        _timer.Start();
    }

    [RelayCommand] 
    private async Task NavigatePontaj() => await Shell.Current.GoToAsync(nameof(PontajPage));
    [RelayCommand] private async Task NavigateIstoric() => await Shell.Current.GoToAsync(nameof(IstoricPage));
    [RelayCommand] private async Task NavigateAngajati() => await Shell.Current.GoToAsync(nameof(AngajatiPage));
    [RelayCommand] private async Task NavigateRaport() => await Shell.Current.GoToAsync(nameof(RaportPage));
    [RelayCommand] private async Task NavigateSarbatori() => await Shell.Current.GoToAsync(nameof(SarbatoriPage));
    [RelayCommand] private async Task NavigateSetari() => await Shell.Current.GoToAsync(nameof(SetariPage));

    [RelayCommand]
    private async Task Logout()
    {
        // Clear any user session data, preferences, etc.
        Preferences.Clear();
        //Preferences.Remove("AngajatId");
        //Preferences.Remove("AngajatNume");
        //Preferences.Remove("IsLoggedIn");

        await Shell.Current.GoToAsync("//LoginPage");
    }
}