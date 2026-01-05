using CheckPrintMaui.ViewModel;

namespace CheckPrintMaui.Pages;

public partial class Payees : ContentPage
{
	private readonly ParentVM _vm;
	public Payees()
	{
		InitializeComponent();
		_vm = new ParentVM();
		BindingContext = _vm;
	}


	public async void AddPayeeClick(object sender,EventArgs e)
	{
        await Shell.Current.GoToAsync("//AddPayee");
    }




    protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _vm.PayeeVM.LoadPayees();
	}


}