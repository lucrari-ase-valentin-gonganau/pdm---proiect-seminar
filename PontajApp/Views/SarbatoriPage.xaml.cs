namespace PontajApp.Views;

public partial class SarbatoriPage : ContentPage
{
	private ViewModels.SarbatoriViewModel _vm;
	public SarbatoriPage(ViewModels.SarbatoriViewModel vm)
	{
		InitializeComponent();
		_vm = vm;
        BindingContext = _vm;
    }
}