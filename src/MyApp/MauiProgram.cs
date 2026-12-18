using Microsoft.Extensions.Logging;

namespace MyApp;

public static class MauiProgram
{
	// Phones call CreateMauiApp() as before. The web project passes UseMauiWeb() through the hook.
	public static MauiApp CreateMauiApp(Action<MauiAppBuilder>? platform = null)
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		platform?.Invoke(builder);
		return builder.Build();
	}
}
