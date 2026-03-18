namespace PontajApp.Views;

public partial class AngajatiPage : ContentPage
{
	private readonly ViewModels.AngajatiViewModel _vm;
	public AngajatiPage(ViewModels.AngajatiViewModel vm)
	{
		InitializeComponent();
		_vm = vm;
		BindingContext = _vm;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _vm.LoadAsync();
	}
}