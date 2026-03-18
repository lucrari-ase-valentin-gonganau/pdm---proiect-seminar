namespace PontajApp.Views;

public partial class RaportPage : ContentPage
{
	private readonly ViewModels.RaportViewModel _vm;
    public RaportPage(ViewModels.RaportViewModel vm)
	{
		InitializeComponent();
		_vm = vm;
		BindingContext = _vm;
    }
}