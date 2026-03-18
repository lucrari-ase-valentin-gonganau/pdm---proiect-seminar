using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PontajApp.Services;

namespace PontajApp.ViewModels;

public class RaportAngajat
{
    public string NumeAngajat { get; set; } = string.Empty;
    public string Departament { get; set; } = string.Empty;
    public int ZileLucrate { get; set; }
    public double TotalOre { get; set; }
    public double OreSuplimentare { get; set; }
    public double ProcentPrezenta { get; set; }
}

public partial class RaportViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] private ObservableCollection<RaportAngajat> raport = new();
    [ObservableProperty] private int lunaSelectata = DateTime.Today.Month;
    [ObservableProperty] private int anSelectat = DateTime.Today.Year;
    [ObservableProperty] private double totalOreEchipa;
    [ObservableProperty] private int zileLucratoareLuna;
    [ObservableProperty] private string lunaNume = string.Empty;

    public List<int> Luni { get; } = Enumerable.Range(1, 12).ToList();
    public List<int> Ani { get; } = Enumerable.Range(DateTime.Today.Year - 2, 4).ToList();

    public RaportViewModel(DatabaseService db)
    {
        _db = db;
        Title = "Raport Lunar";
    }

    [RelayCommand]
    private async Task GenereazaRaportAsync()
    {
        IsBusy = true;
        LunaNume = new DateTime(AnSelectat, LunaSelectata, 1).ToString("MMMM yyyy");

        // Calculare zile lucrătoare
        ZileLucratoareLuna = 0;
        var ziStart = new DateTime(AnSelectat, LunaSelectata, 1);
        var ziEnd = ziStart.AddMonths(1).AddDays(-1);
        for (var d = ziStart; d <= ziEnd; d = d.AddDays(1))
            if (d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday)
                ZileLucratoareLuna++;

        var angajati = await _db.GetAngajatiAsync();
        var pontaje = await _db.GetPontajePentruLunaAsync(LunaSelectata, AnSelectat);

        var raportList = new List<RaportAngajat>();
        foreach (var ang in angajati.Where(a => a.EsteActiv))
        {
            var pontajeAng = pontaje.Where(p => p.AngajatId == ang.Id).ToList();
            var totalOre = Math.Round(pontajeAng.Sum(p => p.OreTotal), 1);
            raportList.Add(new RaportAngajat
            {
                NumeAngajat = ang.NumeComplet,
                Departament = ang.Departament,
                ZileLucrate = pontajeAng.Count,
                TotalOre = totalOre,
                OreSuplimentare = Math.Round(pontajeAng.Sum(p => p.OreSuplimentare), 1),
                ProcentPrezenta = ZileLucratoareLuna > 0
                    ? Math.Round((double)pontajeAng.Count / ZileLucratoareLuna * 100, 1) : 0
            });
        }

        Raport = new ObservableCollection<RaportAngajat>(raportList.OrderByDescending(r => r.ProcentPrezenta));
        TotalOreEchipa = Math.Round(raportList.Sum(r => r.TotalOre), 1);
        IsBusy = false;
    }
}