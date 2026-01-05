using System.Windows.Input;
using CheckPrintMaui.Models;
using CheckPrintMaui.Service;
using CheckPrintMaui.ViewModel;
using CommunityToolkit.Maui.Views;

namespace CheckPrintMaui.Pages;


public partial class Check : ContentPage
{
	private readonly ParentVM _vm;
	public Check(CheckService checkService)
	{
		InitializeComponent();
        _vm = new ParentVM();
		BindingContext = _vm;

	}


	public async void CreatNewChequeClick(object sender,EventArgs e)
	{
		await Shell.Current.GoToAsync("//AddCheck");
	}

	public async void OnViewClicked(object sender,EventArgs e)
	{
        var selectedCheck = (CheckModel)((Button)sender).BindingContext;

        var apiService = new ApiService(); 
        var checkLayoutService = new CheckLayoutService(apiService);

		var vm = new ChequeViewPopupVM(selectedCheck, checkLayoutService);
        await vm.LoadBankLayoutAsync();
        await this.ShowPopupAsync(new ChequeViewPopup(vm));


    }





    protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _vm.CheckVM.LoadChecks();
	}




}