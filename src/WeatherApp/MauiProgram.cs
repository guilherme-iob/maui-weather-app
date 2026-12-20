using Microsoft.Extensions.Logging;
using WeatherApp.Interfaces;
using WeatherApp.Services;
using WeatherApp.ViewModels;
using WeatherApp.Views;
using WeatherApp.Configuration;
using WeatherApp.Core.Interfaces;
using WeatherApp.Core.Services;

namespace WeatherApp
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
                    fonts.AddFont("Poppins-Regular.ttf", "Poppins");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddSingleton<IOpenWeatherApiKeyProvider, OpenWeatherApiKeyProvider>();
            builder.Services.AddSingleton<IGeocodingService, GeocodingService>();
            builder.Services.AddSingleton<IWeatherService, WeatherService>();
            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<ICityStorageService, CityStorageService>();

            builder.Services.AddSingleton<WeatherViewModel>();
            builder.Services.AddTransient<WeatherPage>();

            return builder.Build();
        }
    }
}
