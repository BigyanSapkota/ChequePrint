using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CheckPrintMaui.Models;
using CheckPrintMaui.ViewModel;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Layouts;

namespace CheckPrintMaui.Pages;
  public partial class AddCheckLayout : ContentPage
{
    //private ObservableCollection<CheckLayoutDataModel> Layouts = new ObservableCollection<CheckLayoutDataModel>();
    private readonly ParentVM _vm;

    double x, y;
    public double FontSize { get; set; } = 12;
    public AddCheckLayout()
    {
        InitializeComponent();
        _vm = new ParentVM();
        BindingContext = _vm;

    }




    double startX, startY;

    private void OnPanUpdated(object sender, PanUpdatedEventArgs e)
    {
        if (sender is not Frame frame) return;

        // current bounds (proportional because flags set in XAML)
        var bounds = AbsoluteLayout.GetLayoutBounds(frame);

        switch (e.StatusType)
        {
            case GestureStatus.Started:
                // store starting proportional coordinates
                startX = bounds.X;
                startY = bounds.Y;
                break;

            case GestureStatus.Running:
                // convert pixel delta to proportional delta
                if (CanvasLayout.Width <= 0 || CanvasLayout.Height <= 0) return;

                var deltaProportionalX = e.TotalX / CanvasLayout.Width;
                var deltaProportionalY = e.TotalY / CanvasLayout.Height;

                var newX = startX + deltaProportionalX;
                var newY = startY + deltaProportionalY;

                // clamp 0..1 to avoid positioning off-canvas
                newX = Math.Clamp(newX, 0, 1);
                newY = Math.Clamp(newY, 0, 1);

                // preserve width/height values from current bounds
                var w = bounds.Width;
                var h = bounds.Height;

                AbsoluteLayout.SetLayoutBounds(frame, new Rect(newX, newY, w, h));
                // ensure flags remain proportional
                AbsoluteLayout.SetLayoutFlags(frame, AbsoluteLayoutFlags.PositionProportional);
                break;

            case GestureStatus.Completed:
                //  update VM with new coordinates
                UpdateVmBounds(frame);
                break;
        }
    }





    private void UpdateVmBounds(Frame frame)
    {
        var bounds = AbsoluteLayout.GetLayoutBounds(frame);

        if (frame == NameFrame)
            _vm.CheckLayoutVM.NameBounds = bounds;

        else if (frame == DateFrame)
            _vm.CheckLayoutVM.DateBounds = bounds;

        else if (frame == AmountFrame)
            _vm.CheckLayoutVM.AmountBounds = bounds;

        else if (frame == AmountWordFrame)
            _vm.CheckLayoutVM.WordsBounds = bounds;

        else if (frame == MemoFrame)
            _vm.CheckLayoutVM.MemoBounds = bounds;
    }





    private async void BankPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        var selectedBank = BankPicker.SelectedItem as BankModel;
        if (selectedBank != null)
        {
            await _vm.CheckLayoutVM.LoadLayoutForSelectedBank(selectedBank);
        }
    }









    private void OnIncreasePayeeFont(object sender, EventArgs e)
    {
        _vm.CheckLayoutVM.PayeeFontSize++;
    }

    private void OnDecreasePayeeFont(object sender, EventArgs e)
    {
        if (_vm.CheckLayoutVM.PayeeFontSize > 5)
             _vm.CheckLayoutVM.PayeeFontSize--;
    }

    // DATE
    private void OnIncreaseDateFont(object sender, EventArgs e)
    {
        _vm.CheckLayoutVM.DateFontSize++;
    }

    private void OnDecreaseDateFont(object sender, EventArgs e)
    {
        if (_vm.CheckLayoutVM.DateFontSize > 5)
            _vm.CheckLayoutVM.DateFontSize--;
    }

    // AMOUNT
    private void OnIncreaseAmountFont(object sender, EventArgs e)
    {
        _vm.CheckLayoutVM.AmountFontSize++;
    }

    private void OnDecreaseAmountFont(object sender, EventArgs e)
    {
        if (_vm.CheckLayoutVM.AmountFontSize > 5)
            _vm.CheckLayoutVM.AmountFontSize--;
    }

    // WORDS
    private void OnIncreaseWordsFont(object sender, EventArgs e)
    {
        _vm.CheckLayoutVM.WordsFontSize++;
    }

    private void OnDecreaseWordsFont(object sender, EventArgs e)
    {
        if (_vm.CheckLayoutVM.WordsFontSize > 5)
            _vm.CheckLayoutVM.WordsFontSize--;
    }

    // MEMO
    private void OnIncreaseMemoFont(object sender, EventArgs e)
    {
        _vm.CheckLayoutVM.MemoFontSize++;
    }

    private void OnDecreaseMemoFont(object sender, EventArgs e)
    {
        if (_vm.CheckLayoutVM.MemoFontSize > 5)
            _vm.CheckLayoutVM.MemoFontSize--;
    }






    // public async void OnBankSelected(object sender, EventArgs e)
    //{
    //    var selectedBank = BankPicker.SelectedItem as BankModel;
    //    if (selectedBank == null) return;

    //    await _vm.CheckLayoutVM.LoadLayoutForSelectedBank(selectedBank);
    //    UpdateLayoutPositions();
    //    //_vm.CheckLayoutVM.ApplyLayout(layoutData);
    //}






    private async void OnSaveLayoutClicked(object sender, EventArgs e)
    {
        var payeeBounds = AbsoluteLayout.GetLayoutBounds(NameFrame);
        var dateBounds = AbsoluteLayout.GetLayoutBounds(DateFrame);
        var amountBounds = AbsoluteLayout.GetLayoutBounds(AmountFrame);
        var wordsBounds = AbsoluteLayout.GetLayoutBounds(AmountWordFrame);
        var memoBounds = AbsoluteLayout.GetLayoutBounds(MemoFrame);

        var selectedBank = BankPicker.SelectedItem as BankModel;

        var layout = new CheckLayoutDataModel
        {
            BankName = selectedBank?.BankName ?? "",

            NameX = payeeBounds.X,
            NameY = payeeBounds.Y,
            NameFontSize = _vm.CheckLayoutVM.PayeeFontSize,

            DateX = dateBounds.X,
            DateY = dateBounds.Y,
            DateFontSize = _vm.CheckLayoutVM.DateFontSize,

            AmountX = amountBounds.X,
            AmountY = amountBounds.Y,
            AmountFontSize = _vm.CheckLayoutVM.AmountFontSize,

            AmountInWordX = wordsBounds.X,
            AmountInWordY = wordsBounds.Y,
            AmountInWordFontSize = _vm.CheckLayoutVM.WordsFontSize,

            MemoX = memoBounds.X,
            MemoY = memoBounds.Y,
            MemoFontSize = _vm.CheckLayoutVM.MemoFontSize
        };

        await _vm.CheckLayoutVM.SaveLayout(layout);
        await DisplayAlert("Saved", "Layout saved successfully!", "OK");
    }


    private async void AddNewBankButton(object sender , EventArgs e)
    {
        string bankName = NewBankEntry.Text;
        var data = new BankModel
        {
            BankName = bankName
        };
        await _vm.CheckLayoutVM.AddBank(data);
        await DisplayAlert("Success", "Bank added successfully!", "OK");
    }






    protected override async void OnAppearing()
    {
        base.OnAppearing();
        //_vm.LoadBanksCommand.Execute(null);
        //await _vm.LoadBanksAsync();
        await _vm.CheckLayoutVM.LoadBanksAsync();
    }




}


//---------------------------------------------------------------------------------------------

