using System.ComponentModel;
using CheckPrintMaui.Helpers;
using CheckPrintMaui.Models;
using CheckPrintMaui.Service;
using CheckPrintMaui.ViewModel;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Layouts;

namespace CheckPrintMaui.Pages;



public partial class ChequeViewPopup : Popup
{
    private readonly ChequeViewPopupVM _vm;

    public ChequeViewPopup(ChequeViewPopupVM vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
        _vm.PropertyChanged += Vm_PropertyChanged;

       
        TryRender();
    }



    private void Vm_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ChequeViewPopupVM.CheckLayout))
        {
            TryRender();
        }
    }

    private void TryRender()
    {
        if (_vm.SelectedCheck == null || _vm.CheckLayout == null)
            return;

        CanvasLayout.Children.Clear();
        AddAllFields(_vm.SelectedCheck, _vm.CheckLayout);
    }




    private void AddAllFields(CheckModel check, CheckLayoutDataModel layout)
    {
        AddField(check.PayeeName, layout.NameX, layout.NameY, layout.NameFontSize);
        AddField(check.Amount.ToString("0.00"), layout.AmountX, layout.AmountY, layout.AmountFontSize);
        AddField(check.Date.ToString("yyyy-MM-dd"), layout.DateX, layout.DateY, layout.DateFontSize);
        AddField(check.Memo, layout.MemoX, layout.MemoY, layout.MemoFontSize);

        string amountInWords = NumberToWordsHelper.Convert(check.Amount);
        AddField( amountInWords, layout.AmountInWordX, layout.AmountInWordY, layout.AmountInWordFontSize);
    }

    private void AddField(string value, double x, double y, int fontSize)
    {
        var lbl = new Label
        {
            Text = value,
            FontSize = fontSize,
            TextColor = Colors.Black
        };

        AbsoluteLayout.SetLayoutBounds(lbl, new Rect(x, y, -1, -1));
        AbsoluteLayout.SetLayoutFlags(lbl, AbsoluteLayoutFlags.PositionProportional);

        CanvasLayout.Children.Add(lbl);
    }

    public void OnCloseClicked(object sender, EventArgs e)
    {
        Close();
    }






    private async void OnPrintClicked(object sender, EventArgs e)
    {
        var cheque = _vm.SelectedCheck;
        var layout = _vm.CheckLayout;

        if (cheque == null || layout == null)
            return;

        string appDataFilePath = Path.Combine(FileSystem.Current.AppDataDirectory, "NewCheque.pdf");
        //PdfGenerateHelper.GenerateChequePdf(appDataFilePath, cheque, layout);
        PdfGenerateHelper.GenerateChequePdf_PdfSharp(appDataFilePath, cheque, layout);


        if (!File.Exists(appDataFilePath))
        {
            return;
        }

        string downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        string userFilePath = Path.Combine(downloads, "NewCheque.pdf");
        File.Copy(appDataFilePath, userFilePath, true);

        await Launcher.OpenAsync(new OpenFileRequest
        {
            File = new ReadOnlyFile(userFilePath)
        });





    }
}