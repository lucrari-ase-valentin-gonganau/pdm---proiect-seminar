namespace PontajApp.Views;

public partial class PontajPage : ContentPage
{
	private readonly ViewModels.PontajViewModel _vm;
	public PontajPage(ViewModels.PontajViewModel vm	)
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