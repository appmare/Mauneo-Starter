using MauiWeb.Navigation;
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

		// Pages and their web addresses. Tabs are sections: a link to /about selects the About tab.
		// On phones and desktops these are ordinary dependency-injection registrations.
		builder.Services.AddTransient<MainTabs>();
		builder.Services.AddWebSection<MainPage>("");
		builder.Services.AddWebSection<AboutPage>("about");

#if DEBUG
		builder.Logging.AddDebug();
#endif

		platform?.Invoke(builder);
		return builder.Build();
	}
}
