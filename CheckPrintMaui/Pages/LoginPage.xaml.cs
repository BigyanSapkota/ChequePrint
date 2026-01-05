using CheckPrintMaui.ViewModel;

namespace CheckPrintMaui.Pages;

public partial class LoginPage : ContentPage
{
	private readonly ParentVM _vm;
    public LoginPage()
	{
		InitializeComponent();
		_vm = new ParentVM();
		BindingContext = _vm;

    }
}