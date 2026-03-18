using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PontajApp.Models;
using PontajApp.Services;

namespace PontajApp.ViewModels;

public partial class IstoricViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] private ObservableCollection<Pontaj> pontaje = new();
    [ObservableProperty] private ObservableCollection<Angajat> angajati = new();
    [ObservableProperty] private Angajat? angajatFiltru;
    [ObservableProperty] private DateTime dataStart = DateTime.Today.AddDays(-30);
    [ObservableProperty] private DateTime dataEnd = DateTime.Today;
    [ObservableProperty] private double totalOre;
    [ObservableProperty] private double totalOreSuplimentare;
    [ObservableProperty] private int totalZile;

    public IstoricViewModel(DatabaseService db)
    {
        _db = db;
        Title = "Istoric Pontaj";
    }

    public async Task LoadAsync()
    {
        var angList = await _db.GetAngajatiAsync();
        Angajati = new ObservableCollection<Angajat>(angList);

        var angajatId = Preferences.Get("AngajatId", 0);
        AngajatFiltru = Angajati.FirstOrDefault(a => a.Id == angajatId) ?? Angajati.FirstOrDefault();

        await FiltreazaAsync();
    }

    [RelayCommand]
    private async Task FiltreazaAsync()
    {
        IsBusy = true;
        List<Pontaj> lista;

        if (AngajatFiltru != null)
            lista = await _db.GetPontajePentruAngajatAsync(AngajatFiltru.Id);
        else
            lista = await _db.GetPontajeAsync();

        var angajatiDict = Angajati.ToDictionary(a => a.Id, a => a.NumeComplet);

        var filtrate = lista
            .Where(p => p.Data.Date >= DataStart.Date && p.Data.Date <= DataEnd.Date)
            .OrderByDescending(p => p.Data)
            .ToList();

        foreach (var p in filtrate)
            p.NumeAngajat = angajatiDict.GetValueOrDefault(p.AngajatId, "Necunoscut");

        Pontaje = new ObservableCollection<Pontaj>(filtrate);
        TotalZile = filtrate.Count;
        TotalOre = Math.Round(filtrate.Sum(p => p.OreTotal), 1);
        TotalOreSuplimentare = Math.Round(filtrate.Sum(p => p.OreSuplimentare), 1);
        IsBusy = false;
    }

    [RelayCommand]
    private async Task StergePontajAsync(Pontaj pontaj)
    {
        bool confirm = await Shell.Current.DisplayAlertAsync("Confirmare",
            $"Ștergeți pontajul din {pontaj.Data:dd.MM.yyyy}?", "Da", "Nu");
        if (confirm)
        {
            await _db.DeletePontajAsync(pontaj);
            Pontaje.Remove(pontaj);
        }
    }
}