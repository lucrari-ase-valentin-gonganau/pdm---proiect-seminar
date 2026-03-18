using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PontajApp.Models;
using PontajApp.Services;

namespace PontajApp.ViewModels;

public partial class PontajViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] private ObservableCollection<Angajat> angajati = new();
    [ObservableProperty] private Angajat? angajatSelectat;
    [ObservableProperty] private DateTime dataSelectata = DateTime.Today;
    [ObservableProperty] private TimeSpan oraIntrare = new(8, 0, 0);
    [ObservableProperty] private TimeSpan oraIesire = new(17, 0, 0);
    [ObservableProperty] private string observatii = string.Empty;
    [ObservableProperty] private string tipZiSelectat = "Normal";
    [ObservableProperty] private string mesajStatus = string.Empty;
    [ObservableProperty] private double oreCalculate;

    public List<string> TipuriZi { get; } = new() { "Normal", "Concediu", "Medical", "Sărbătoare Legală" };

    public PontajViewModel(DatabaseService db)
    {
        _db = db;
        Title = "Înregistrare Pontaj";
    }

    public async Task LoadAsync()
    {
        var lista = await _db.GetAngajatiAsync();
        Angajati = new ObservableCollection<Angajat>(lista);

        var angajatId = Preferences.Get("AngajatId", 0);
        AngajatSelectat = Angajati.FirstOrDefault(a => a.Id == angajatId) ?? Angajati.FirstOrDefault();

        CalculeazaOre();
    }

    partial void OnOraIntrareChanged(TimeSpan value) => CalculeazaOre();
    partial void OnOraIesireChanged(TimeSpan value) => CalculeazaOre();

    private void CalculeazaOre()
    {
        var diff = OraIesire - OraIntrare;
        OreCalculate = diff.TotalHours > 0 ? Math.Round(diff.TotalHours, 2) : 0;
    }

    [RelayCommand]
    private async Task SalveazaPontajAsync()
    {
        if (AngajatSelectat is null)
        {
            MesajStatus = "Selectati un angajat!";
            return;
        }
        if (OraIesire <= OraIntrare)
        {
            MesajStatus = "Ora de iesire trebuie sa fie dupa ora de intrare!";
            return;
        }

        IsBusy = true;

        // Verifica daca exista deja pontaj pentru ziua respectiva
        var existent = await _db.GetPontajZiAngajatAsync(AngajatSelectat.Id, DataSelectata);
        if (existent != null)
        {
            existent.OraIntrare = OraIntrare;
            existent.OraIesire = OraIesire;
            existent.Observatii = Observatii;
            existent.TipZi = TipZiSelectat;
            await _db.SavePontajAsync(existent);
            MesajStatus = "Pontaj actualizat cu succes!";
        }
        else
        {
            var pontaj = new Pontaj
            {
                AngajatId = AngajatSelectat.Id,
                Data = DataSelectata,
                OraIntrare = OraIntrare,
                OraIesire = OraIesire,
                Observatii = Observatii,
                TipZi = TipZiSelectat
            };
            await _db.SavePontajAsync(pontaj);
            MesajStatus = "Pontaj înregistrat cu succes!";
        }

        IsBusy = false;
    }

    [RelayCommand]
    private void SetOraAcum()
    {
        var acum = DateTime.Now.TimeOfDay;
        // Dacă nu e setat întrarea, setăm intrarea, altfel ieșirea
        if (OraIntrare == new TimeSpan(8, 0, 0))
            OraIntrare = acum;
        else
            OraIesire = acum;
    }
}