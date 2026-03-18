namespace PontajApp.Views;
public partial class SetariPage : ContentPage
{
	private readonly ViewModels.SetariViewModel _vm;
	public SetariPage(ViewModels.SetariViewModel vm)
	{
		InitializeComponent();
		_vm = vm;
		BindingContext = _vm;
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadDataAsync();
    }
}