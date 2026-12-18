using MauiWeb.Hosting;
using MyApp;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// The same MAUI app as the phone and desktop ones, served as a website.
app.MapMauiWeb(() => MauiProgram.CreateMauiApp(b => b.UseMauiWeb()), options =>
{
    options.Title = "MyApp";
    // Browser tabs and search results show "About · MyApp"; the app's own tabs keep "About".
    options.TitleFormat = "{0} · MyApp";
    // Free on localhost and private hosts. A public domain reads its key from configuration
    // (appsettings.json, user secrets or the MAUIWEB_LICENSE_KEY environment variable).
    options.LicenseKey = builder.Configuration["MauiWeb:LicenseKey"];
});

app.Run();
