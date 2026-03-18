namespace PontajApp.Views;

public partial class IstoricPage : ContentPage
{
	private readonly ViewModels.IstoricViewModel _vm;
	public IstoricPage(ViewModels.IstoricViewModel vm)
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