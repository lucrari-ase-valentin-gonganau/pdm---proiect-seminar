using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PontajApp.Services;

namespace PontajApp.ViewModels;


public partial class SetariViewModel : BaseViewModel
{
    private readonly DatabaseService _service;
    

    [ObservableProperty]
    private string utilizator;

    [ObservableProperty]
    private bool isNotBusy = true;

    [ObservableProperty]
    private string eroareUtilizator = string.Empty;

    public async Task LoadDataAsync()
    {
        IsBusy = true;

        await Task.Delay(500); // Simulare autentificare

        IsBusy = false;

    }

    [RelayCommand]
    public async Task Schimba()
    {

        if (string.IsNullOrWhiteSpace(Utilizator)) {
            return;
        }

        IsNotBusy = false;

        try
        {
            await Task.Delay(500); // Simulare autentificare

            IsBusy = true;
        }
        catch { }
        finally
        {
            IsNotBusy = true;
        }

    }
}


    
