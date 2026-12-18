# MauiWeb Starter: a .NET MAUI app that is also a website

The `dotnet new maui` app, served as a website by [MauiWeb](https://mauiweb.appmare.com) from a second
project. The same XAML pages and C# run on Android, iOS, Mac and Windows, and in the browser.

| Desktop browser | Phone browser, after a tap |
| --- | --- |
| ![Desktop](docs/desktop.png) | ![Phone](docs/clicked.png) |

## Run it

You need the .NET 11 SDK and the .NET MAUI workload (`dotnet workload install maui`).

```bash
dotnet run --project src/MyApp.Web
```

Open <http://localhost:5280>. MauiWeb is free on localhost and private hosts, with no key.
The phone and desktop apps build from `src/MyApp` as usual.

## The layout

```
src/
  MyApp/        the MAUI app: pages, view models, resources. Targets net11.0 too.
  MyApp.Web/    an ASP.NET Core project that serves MyApp as a website.
```

A link to `/about` opens the About tab, an unknown address gets a 404, and every page has its own title and
description for search engines.

To build the phone app, build the MAUI project itself (the solution also holds the web project, which has no
phone targets):

```bash
dotnet build src/MyApp/MyApp.csproj -f net11.0-android
```

Two projects keep server-only code, such as database access and keys, out of the phone app.
For a single project instead, see [MauiWeb-Starter-SingleProject](https://github.com/appmare/MauiWeb-Starter-SingleProject).

## Every change, one commit each

Read the history to see exactly what a MAUI app needs. Nothing else was edited.

| Step | Commit | What changes |
| --- | --- | --- |
| 0 | A new .NET MAUI app | `dotnet new maui -n MyApp`, untouched. |
| 1 | Build for plain net11.0 | `net11.0` added to `TargetFrameworks`; `OutputType Exe` only for the phone and desktop targets, so `net11.0` builds as a library. |
| 2 | A hook in `CreateMauiApp` | `CreateMauiApp(Action<MauiAppBuilder>? platform = null)`. Phones call it as before. |
| 3 | The web project | `dotnet new web`, `dotnet add package AppMare.MauiWeb`, a reference to `MyApp`, and `MapMauiWeb` in `Program.cs`. |
| 4 | Images and fonts | The web project copies `MyApp/Resources` next to the server. |
| 5 | Port 5280, this README | |
| 6 | Page addresses and a website navbar | `AppMare.MauiWeb.Controls` in `MyApp` (all targets); the Shell becomes a `TabbedPage` that is a navbar on the web; `AddWebSection` gives Home `/` and About `/about`; `Seo.Description` per page; `TitleFormat` in `Program.cs`. |

The web project's whole `Program.cs`:

```csharp
using MauiWeb.Hosting;
using MyApp;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapMauiWeb(() => MauiProgram.CreateMauiApp(b => b.UseMauiWeb()), options =>
{
    options.Title = "MyApp";
    options.TitleFormat = "{0} · MyApp";
    options.LicenseKey = builder.Configuration["MauiWeb:LicenseKey"];
});

app.Run();
```

## Next

- [Docs](https://mauiweb.appmare.com/docs.html): page addresses, the website navbar, search engines, deploying.
- [Live sites](https://mauiweb.appmare.com/live-sites.html) and the [gallery](https://mauiweb.appmare.com/gallery.html): every control running in the browser.
- A live domain needs a license, from $249 a year. Open-source projects and students get one free.

## License

This sample is MIT. MauiWeb itself is a commercial package by [AppMare](https://appmare.com), free for local development.
