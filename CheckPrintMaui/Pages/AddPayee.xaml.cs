using CheckPrintMaui.Models;
using CheckPrintMaui.ViewModel;

namespace CheckPrintMaui.Pages;

[QueryProperty(nameof(SelectedPayeeData),"SelectedPayee")]
public partial class AddPayee : ContentPage
{
	private readonly ParentVM _vm;
	public AddPayee()
	{
		InitializeComponent();
		_vm = new ParentVM();
		BindingContext = _vm;
	}




    private PayeeModel _selectedPayeeData;
    public PayeeModel SelectedPayeeData
    {
        get => _selectedPayeeData;
        set
        {
            _selectedPayeeData = value;
            _vm.PayeeVM.SelectedPayee = value;
        }
    }




    private async void AddNewPayeeClick(object sender, EventArgs e)
	{
		try
		{
			string payeeName = PayeeEntry.Text;
			string Category = CategoryEntry.Text;
			string Address = AddressEntry.Text;
			var bankAccount = AccountEntry.Text;

			var bankName = BankNamePicker.SelectedItem as BankModel;

			var data = new PayeeModel
			{
				PayeeName = payeeName,
				Category = CategoryEntry.Text,
				BankAccount = bankAccount,
				BankName = bankName?.BankName,
				Address = AddressEntry.Text,
			};

			await _vm.PayeeVM.AddPayee(data);
			await DisplayAlert("Saved", "Payee Added successfully!", "OK");
        }
		catch(Exception ex)
		{
			await DisplayAlert("Error", ex.Message, "OK");
        }
    }



    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CheckLayoutVM.LoadBanksAsync();
    }



}