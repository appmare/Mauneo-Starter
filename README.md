# Mauneo Starter: a .NET MAUI app that is also a website

The `dotnet new maui` app, served as a website by [Mauneo](https://mauneo.com) from a second
project. The same XAML pages and C# run on Android, iOS, Mac and Windows, and in the browser.

| Desktop browser | Phone browser, after a tap |
| --- | --- |
| ![Desktop](docs/desktop.png) | ![Phone](docs/clicked.png) |

## Run it

You need the .NET 11 SDK and the .NET MAUI workload (`dotnet workload install maui`).

```bash
dotnet run --project src/MyApp.Web
```

Open <http://localhost:5280>. Mauneo is free on localhost and private hosts, with no key.
The phone and desktop apps build from `src/MyApp` as usual.

### In the browser, with no server (preview)

`src/MyApp.Browser` publishes the same app as plain web files: its C# becomes JavaScript and runs in the visitor's
browser. It is one project file; the app itself has no change for it. You also need [Node.js](https://nodejs.org) 22 or
later, on the computer that builds.

```bash
cd src/MyApp.Browser
dotnet run                  # http://localhost:5290
dotnet publish -c Release   # the site: bin/Release/net11.0/publish/wwwroot
```

It uses [AppMare.Mauneo.Maui.Browser](https://www.nuget.org/packages/AppMare.Mauneo.Maui.Browser) 1.4.2-preview.5. Which of the two
to choose: [Mauneo's documentation](https://mauneo.com/docs.html#browser).

## The layout

```
src/
  MyApp/        the MAUI app: pages, view models, resources. Targets net11.0 too.
  MyApp.Web/    an ASP.NET Core project that serves MyApp as a website.
  MyApp.Browser/  the same website as plain files that run in the visitor's browser (preview).
```

A link to `/about` opens the About tab, an unknown address gets a 404, and every page has its own title and
description for search engines.

To build the phone app, build the MAUI project itself (the solution also holds the web project, which has no
phone targets):

```bash
dotnet build src/MyApp/MyApp.csproj -f net11.0-android
```

Two projects keep server-only code, such as database access and keys, out of the phone app.
For a single project instead, see [Mauneo-Starter-SingleProject](https://github.com/appmare/Mauneo-Starter-SingleProject).

## Every change, one commit each

Read the history to see exactly what a MAUI app needs. Nothing else was edited.

| Step | Commit | What changes |
| --- | --- | --- |
| 0 | A new .NET MAUI app | `dotnet new maui -n MyApp`, untouched. |
| 1 | Build for plain net11.0 | `net11.0` added to `TargetFrameworks`; `OutputType Exe` only for the phone and desktop targets, so `net11.0` builds as a library. |
| 2 | A hook in `CreateMauiApp` | `CreateMauiApp(Action<MauiAppBuilder>? platform = null)`. Phones call it as before. |
| 3 | The web project | `dotnet new web`, `dotnet add package AppMare.Mauneo.Maui`, a reference to `MyApp`, and `MapMauneo` in `Program.cs`. |
| 4 | Images and fonts | The web project copies `MyApp/Resources` next to the server. |
| 5 | Port 5280, this README | |
| 6 | Page addresses and a website navbar | `AppMare.Mauneo.Controls` in `MyApp` (all targets); the Shell becomes a `TabbedPage` that is a navbar on the web; `AddWebSection` gives Home `/` and About `/about`; `Seo.Description` per page; `TitleFormat` in `Program.cs`. |

The web project's whole `Program.cs`:

```csharp
using Mauneo.Hosting;
using MyApp;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapMauneo(() => MauiProgram.CreateMauiApp(b => b.UseMauneo()), options =>
{
    options.Title = "MyApp";
    options.TitleFormat = "{0} · MyApp";
    options.LicenseKey = builder.Configuration["Mauneo:LicenseKey"];
});

app.Run();
```

## Next

- [Docs](https://mauneo.com/docs.html): page addresses, the website navbar, search engines, deploying.
- [Live sites](https://mauneo.com/live-sites.html) and the [gallery](https://mauneo.com/gallery.html): every control running in the browser.
- A site in production needs a license for each developer, from $599 a year, with a 30-day free trial. Open-source projects and students get one free.

## More samples

All the samples, questions and bug reports are in [Mauneo: web support for .NET MAUI](https://github.com/appmare/Mauneo-Maui-Web).

## License

This sample is MIT. Mauneo itself is a commercial package by [AppMare](https://appmare.com), free for local development.
