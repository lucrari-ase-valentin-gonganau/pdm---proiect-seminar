using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PontajApp.Models;
using PontajApp.Services;

namespace PontajApp.ViewModels;

public partial class SarbatoriViewModel : BaseViewModel
{
    private readonly HolidayService _service;

    [ObservableProperty] private ObservableCollection<HolidayApiResponse> sarbatori = new();
    [ObservableProperty] private int anSelectat = DateTime.Today.Year;
    [ObservableProperty] private string statusText = "";
    [ObservableProperty] private bool esteOnline = true;

    public List<int> AniDisponibili { get; } = Enumerable.Range(DateTime.Today.Year - 1, 3).ToList();

    public SarbatoriViewModel(HolidayService service)
    {
        _service = service;
        Title = "Sarbatori Legale Romania";
    }

    [RelayCommand]
    private async Task IncarcaSarbatoriAsync()
    {
        Console.WriteLine("IncarcaSarbatoriAsync started");

        IsBusy = true;
        StatusText = "Se incarca date de pe internet...";

        var lista = await _service.GetSarbatoriAsync(AnSelectat);
        Console.WriteLine($"Received {lista.Count} items from service");

        Sarbatori.Clear();
        foreach (var item in lista)
        {
            Console.WriteLine($"Adding: {item.LocalName} - Date: {item.Date}");
            Sarbatori.Add(item);
        }

        Console.WriteLine($"Sarbatori collection now has {Sarbatori.Count} items");

        EsteOnline = lista.Any(h => !string.IsNullOrEmpty(h.CountryCode));
        StatusText = EsteOnline
            ? $"{lista.Count} sarbatori legale incarcate pentru {AnSelectat}"
            : $"Date offline - {lista.Count} sarbatori pentru {AnSelectat}";

        IsBusy = false;
    }
}