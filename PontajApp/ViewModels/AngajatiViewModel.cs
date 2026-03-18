using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PontajApp.Models;
using PontajApp.Services;

namespace PontajApp.ViewModels;

public partial class AngajatiViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] private ObservableCollection<Angajat> angajati = new();
    [ObservableProperty] private Angajat angajatForm = new();
    [ObservableProperty] private bool esteFormularVizibil;
    [ObservableProperty] private string titluFormular = "Angajat Nou";
    [ObservableProperty] private List<string> departamente = new() { "IT", "HR", "Financiar", "Vanzari", "Marketing", "Productie", "Management" };

    public AngajatiViewModel(DatabaseService db)
    {
        _db = db;
        Title = "Gestionare Angajati";
    }

    public async Task LoadAsync()
    {
        var lista = await _db.GetAngajatiAsync();
        Angajati = new ObservableCollection<Angajat>(lista);
    }

    [RelayCommand]
    private void AdaugaAngajat()
    {
        AngajatForm = new Angajat { DataAngajare = DateTime.Today };
        TitluFormular = "Angajat Nou";
        EsteFormularVizibil = true;
    }

    [RelayCommand]
    private void EditeazaAngajat(Angajat angajat)
    {
        AngajatForm = new Angajat
        {
            Id = angajat.Id,
            Nume = angajat.Nume,
            Prenume = angajat.Prenume,
            Departament = angajat.Departament,
            Functie = angajat.Functie,
            Email = angajat.Email,
            EsteActiv = angajat.EsteActiv,
            DataAngajare = angajat.DataAngajare
        };
        TitluFormular = "Editare Angajat";
        EsteFormularVizibil = true;
    }

    [RelayCommand]
    private async Task SalveazaAngajatAsync()
    {
        if (string.IsNullOrWhiteSpace(AngajatForm.Nume))
        {
            await Shell.Current.DisplayAlertAsync("Eroare", "Numele este obligatoriu!", "OK");
            return;
        }

        await _db.SaveAngajatAsync(AngajatForm);
        await LoadAsync();
        EsteFormularVizibil = false;
    }

    [RelayCommand]
    private void AnuleazaFormular() => EsteFormularVizibil = false;

    [RelayCommand]
    private async Task StergeAngajatAsync(Angajat angajat)
    {
        bool confirm = await Shell.Current.DisplayAlertAsync("Confirmare",
            $"Stergeți angajatul {angajat.NumeComplet}?", "Da", "Nu");
        if (!confirm) return;

        await _db.DeleteAngajatAsync(angajat);
        Angajati.Remove(angajat);
    }
}