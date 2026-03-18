namespace PontajApp.Views;

public partial class LoginPage : ContentPage
{
    private readonly ViewModels.LoginViewModel _vm;

    public LoginPage(ViewModels.LoginViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAngajatiAsync();
    }
}