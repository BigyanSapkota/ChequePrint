using CheckPrintMaui.Pages;
using CheckPrintMaui.Service;
using CheckPrintMaui.ViewModel;
using CommunityToolkit.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CheckPrintMaui
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif


            builder.Services.AddSingleton<ApiService>();
            builder.Services.AddSingleton<CheckService>();
            builder.Services.AddSingleton<CheckLayoutService>();
            builder.Services.AddSingleton<PayeeService>();


            builder.Services.AddTransient<ParentVM>();
            builder.Services.AddTransient<CheckLayoutVM>();
            builder.Services.AddTransient<CheckVM>();
            builder.Services.AddTransient<PayeeVM>();


            builder.Services.AddTransient<Check>();
            builder.Services.AddTransient<AddCheck>();
            builder.Services.AddTransient<AddCheckLayout>();
            builder.Services.AddTransient<Payees>();
            builder.Services.AddTransient<AddPayee>();
            builder.Services.AddTransient<ChequeViewPopup>();
            builder.Services.AddTransient<DownloadFile>();






            return builder.Build();
        }
    }
}
