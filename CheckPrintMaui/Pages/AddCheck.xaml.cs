
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CheckPrintMaui.Models;
using CheckPrintMaui.ViewModel;
using static CheckPrintMaui.Pages.AddLayoutPopup;

namespace CheckPrintMaui.Pages;

[QueryProperty(nameof(SelectedCheckData), "SelectedCheck")]
public partial class AddCheck : ContentPage
{

    private readonly ParentVM _vm;
	public AddCheck()
	{
		InitializeComponent();
        _vm = new ParentVM();
         BindingContext = _vm;    
    }


    private CheckModel _selectedCheckData;
    public CheckModel SelectedCheckData
    {
        get => _selectedCheckData;
        set
        {
            _selectedCheckData = value;
            //_vm.CheckVM.LoadCheckForUpdate(value);
            _vm.CheckVM.SelectedCheck = value;
        }
    }




    private async void SaveCheckClick(object sender, EventArgs e)
    {
        
        try
        {
            
            string PayeeName = string.Empty;
            var existingPayee = PayeePicker.SelectedItem as PayeeModel;
            if(existingPayee == null)
            {
                 PayeeName = PayeeNameEntry.Text;
            }
            else
            {
                 PayeeName = existingPayee.PayeeName;
            }


               //DateTime date = DateEntry.Date;
              DateTime date = DateTime.SpecifyKind(DateEntry.Date, DateTimeKind.Utc);
            //string newBankName = NewBankEntry.Text;
            //string amountWords = AmountWordsEntry.Text;

            string memo = MemoEntry.Text;

            decimal amount = 0;
            decimal.TryParse(AmountEntry.Text, out amount);


            var selectedBank = BankPicker.SelectedItem as BankModel;
            //string newBankName = NewBankEntry.Text;



            var data = new CheckModel
            {
                PayeeName = PayeeName,
                Date = date,
                BankName = selectedBank?.BankName,
                Amount = amount,
                Memo = memo
            };

            await _vm.CheckVM.SaveCheck(data);

            await DisplayAlert("Saved", "Check Added successfully!", "OK");
            ClearForm();
            
        }
        catch(Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "Error");
        }
    }




    private void ClearForm()
    {
        DateEntry.Date = DateTime.Now;
        PayeeNameEntry.Text = string.Empty;
        AmountEntry.Text = string.Empty;
        MemoEntry.Text = string.Empty;
        BankPicker.SelectedItem = null;
      
    }




    protected override async void OnAppearing()
    {
        base.OnAppearing();
        //await _vm.CheckLayoutVM.LoadBanksAsync();
        var check = _vm.CheckVM.SelectedCheck;

        // ? Load picker data for EDIT
        await _vm.PayeeVM.LoadPayees();
        await _vm.CheckLayoutVM.LoadBanksAsync();

    }



    //protected override async void OnAppearing()
    //{
    //    base.OnAppearing();

    //    if (CheckVM.SelectedCheck == null)
    //        CheckVM.SelectedCheck = new CheckModel(); // ADD MODE SAFETY

    //    var check = CheckVM.SelectedCheck;

    //    await PayeeVM.LoadPayeesAsync(check.PayeeId);
    //    await CheckLayoutVM.LoadBanksAsync(check.BankId);
    //}



}