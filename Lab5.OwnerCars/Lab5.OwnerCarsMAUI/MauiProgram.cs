using Lab5.OwnerCarsData.Interfaces;
using Lab5.OwnerCarsData.Services;
using Lab5.OwnerCarsMAUI.ViewModels;
using Microsoft.Extensions.Logging;

namespace Lab5.OwnerCarsMAUI;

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

		builder.Services.AddSingleton<IOwnerApiClient, OwnerApiClient>();
		builder.Services.AddSingleton<IOwnerDataRepository, OwnerDataRepository>();
		builder.Services.AddSingleton<MainPageViewModel>();
		builder.Services.AddSingleton<MainPage>();
		builder.Services.AddSingleton<CarsPageViewModel>();
		builder.Services.AddSingleton<CarsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
