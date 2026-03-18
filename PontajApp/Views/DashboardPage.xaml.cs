namespace PontajApp.Views;

public partial class DashboardPage : ContentPage
{
	private readonly ViewModels.DashboardViewModel _vm;
	public DashboardPage(ViewModels.DashboardViewModel vm)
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