using System.Collections.ObjectModel;
using CheckPrintMaui.Models;
using CommunityToolkit.Maui.Views;
namespace CheckPrintMaui.Pages;

public partial class AddLayoutPopup : Popup
{
    public AddLayoutPopup()
    {
        InitializeComponent();
    }

    double startX, startY;
    const double DragSpeed = 0.01; 

    private void Field_PanUpdated(object sender, PanUpdatedEventArgs e)
    {
        if (sender is not Label field)
            return;

        switch (e.StatusType)
        {
            case GestureStatus.Started:
                // Get current position
                var bounds = AbsoluteLayout.GetLayoutBounds(field);
                startX = bounds.X;
                startY = bounds.Y;
                break;

            case GestureStatus.Running:

                // Calculate new position with drag speed
                double newX = startX + (e.TotalX * DragSpeed);
                double newY = startY + (e.TotalY * DragSpeed);

                // Make sure layout is fully measured
                double layoutWidth = CheckLayoutPreview.Width;
                double layoutHeight = CheckLayoutPreview.Height;

                if (layoutWidth <= 0 || layoutHeight <= 0)
                    return; // Wait until layout is measured

                // Get field size (use Measure if width/height not yet set)
                double fieldWidth = field.Width > 0 ? field.Width : field.Measure(double.PositiveInfinity, double.PositiveInfinity).Request.Width;
                double fieldHeight = field.Height > 0 ? field.Height : field.Measure(double.PositiveInfinity, double.PositiveInfinity).Request.Height;

                // Keep field inside layout boundaries
                newX = Math.Max(0, Math.Min(newX, layoutWidth - fieldWidth));
                newY = Math.Max(0, Math.Min(newY, layoutHeight - fieldHeight));

                // Move the field
                AbsoluteLayout.SetLayoutBounds(field, new Rect(newX, newY, fieldWidth, fieldHeight));
                break;
        }
    }


    //private async void SaveLayout_Clicked(object sender, EventArgs e)
    //{
    //    Close();
    //}

public static class LayoutStore
{
    // Shared list of saved layouts
    public static ObservableCollection<CheckLayoutDataModel> SavedLayouts { get; } = new ObservableCollection<CheckLayoutDataModel>();
}

 




    private void SaveLayout_Clicked(object sender, EventArgs e)
    {
        // Get Bank info
        var bankName = ((Entry)Content.FindByName("BankNameEntry"))?.Text ?? "Unknown";
        var bankCode = ((Entry)Content.FindByName("BankCodeEntry"))?.Text ?? "";

        // Get positions of fields
        var nameBounds = AbsoluteLayout.GetLayoutBounds(NameField);
        var amountBounds = AbsoluteLayout.GetLayoutBounds(AmountField);
        var amountInWordBounds = AbsoluteLayout.GetLayoutBounds(AmountInWordField);
        var dateBounds = AbsoluteLayout.GetLayoutBounds(DateField);

        var BankLayout = new CheckLayoutDataModel
        {
            BankName = bankName,
            BankCode = bankCode,
            NameX = nameBounds.X,
            NameY = nameBounds.Y,
            AmountX = amountBounds.X,
            AmountY = amountBounds.Y,
            AmountInWordX = amountInWordBounds.X,
            AmountInWordY = amountInWordBounds.Y,
            DateX = dateBounds.X,
            DateY = dateBounds.Y
        };

        LayoutStore.SavedLayouts.Add(BankLayout);

        Close(BankLayout); 
    }



}