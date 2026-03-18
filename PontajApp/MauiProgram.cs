using Microsoft.Extensions.Logging;
using PontajApp.Services;
using PontajApp.ViewModels;
using PontajApp.Views;

namespace PontajApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });


            // Services
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<HolidayService>();
            builder.Services.AddSingleton<HttpClient>();

            // ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<PontajViewModel>();
            builder.Services.AddTransient<IstoricViewModel>();
            builder.Services.AddTransient<AngajatiViewModel>();
            builder.Services.AddTransient<RaportViewModel>();
            builder.Services.AddTransient<SarbatoriViewModel>();
            builder.Services.AddTransient<SetariViewModel>();

            // Pages
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<PontajPage>();
            builder.Services.AddTransient<IstoricPage>();
            builder.Services.AddTransient<AngajatiPage>();
            builder.Services.AddTransient<RaportPage>();
            builder.Services.AddTransient<SarbatoriPage>();
            builder.Services.AddTransient<SetariPage>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
