using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CheckPrintMaui.Models;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using Colors = QuestPDF.Helpers.Colors;


namespace CheckPrintMaui.Helpers
{
    public class PdfGenerateHelper
    {
        static PdfGenerateHelper()
        {
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        }


        //public static void GenerateChequePdf(string filePath, CheckModel cheque, CheckLayoutDataModel layout)
        //{
        //    Document.Create(container =>
        //    {
        //        container.Page(page =>
        //        {
        //            page.Size(595, 280);
        //            page.Margin(0);
        //            page.PageColor(Colors.White);

        //            // ✅ Define Content only once
        //            page.Content().Element(e =>
        //            {
        //                e.Column(column =>
        //                {
        //                    // DATE
        //                    column.Item().PaddingLeft((float)layout.DateX)
        //                                .PaddingTop((float)layout.DateY)
        //                                .Text(cheque.Date.ToString("dd/MM/yyyy"))
        //                                .FontSize(layout.DateFontSize);

        //                    // PAYEE NAME
        //                    column.Item().PaddingLeft((float)layout.NameX)
        //                                .PaddingTop((float)layout.NameY)
        //                                .Text(cheque.PayeeName)
        //                                .FontSize(layout.NameFontSize)
        //                                .Bold();

        //                    // AMOUNT
        //                    column.Item().PaddingLeft((float)layout.AmountX)
        //                                .PaddingTop((float)layout.AmountY)
        //                                .Text(cheque.Amount.ToString("0.00"))
        //                                .FontSize(layout.AmountFontSize);

        //                    // MEMO
        //                    column.Item().PaddingLeft((float)layout.MemoX)
        //                                .PaddingTop((float)layout.MemoY)
        //                                .Text(cheque.Memo ?? string.Empty)
        //                                .FontSize(layout.MemoFontSize);
        //                });
        //            });
        //        });
        //    })
        //    .GeneratePdf(filePath);
        //}





public static void GenerateChequePdf_PdfSharp(string filePath, CheckModel cheque, CheckLayoutDataModel layout)
    {
            var document = new PdfDocument();
        var page = document.AddPage();
        page.Width = 595; // A4 width in points
        page.Height = 280; // Custom cheque height
        var gfx = XGraphics.FromPdfPage(page);

        var font = new XFont("Arial", layout.DateFontSize);

            // DATE
            gfx.DrawString(
                cheque.Date.ToString("dd/MM/yyyy"),
                new XFont("Arial", layout.DateFontSize),
                XBrushes.Black,
                new XPoint(
                layout.DateX * page.Width,
                layout.DateY * page.Height
                )
            );

            // PAYEE NAME
            gfx.DrawString(
             cheque.PayeeName,
             new XFont("Arial", layout.NameFontSize, XFontStyle.Bold),
             XBrushes.Black,
             new XPoint(
                 layout.NameX * page.Width,
                 layout.NameY * page.Height
             )
         );

            gfx.DrawString(
             cheque.Amount.ToString("0.00"),
             new XFont("Arial", layout.AmountFontSize),
             XBrushes.Black,
             new XPoint(
                 layout.AmountX * page.Width,
                 layout.AmountY * page.Height
               )
           );

            gfx.DrawString(
             cheque.Memo ?? string.Empty,
             new XFont("Arial", layout.MemoFontSize),
             XBrushes.Black,
             new XPoint(
                 layout.MemoX * page.Width,
                 layout.MemoY * page.Height
               )
             );

            document.Save(filePath);
    }












}
}
