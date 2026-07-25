using Microsoft.Extensions.Logging;
using Atlas.Database;
using Atlas.Services;

namespace Atlas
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


            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "Atlas.db3"
            );


            builder.Services.AddSingleton(
                new AtlasDatabase(dbPath)
            );

            builder.Services.AddSingleton<CustomerService>();

            builder.Services.AddTransient<Pages.AddCustomerPage>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}