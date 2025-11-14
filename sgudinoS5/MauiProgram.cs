using Microsoft.Extensions.Logging;
using sgudinoS5.Clases;

namespace sgudinoS5;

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

        string dbPath = Clases.FileAccessHelper.GetLocalFilePath("dbPersonas.db3");
        builder.Services.AddSingleton<PersonaRepository>
        (s => ActivatorUtilities.CreateInstance<PersonaRepository>(s, dbPath));

        // Register MainPage with dependency injection
        builder.Services.AddTransient<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
