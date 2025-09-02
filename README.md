![](nuget.png)
# Plugin.Maui.DebugOverlay

`Plugin.Maui.DebugOverlay` provides a small developer ribbon overlay for indicating development or preview builds.

![screenshot of a mac app with the ribbon](images/mac_screenshot.png)

## Install Plugin

[![NuGet](https://img.shields.io/nuget/v/Plugin.Maui.DebugOverlay.svg?label=NuGet)](https://www.nuget.org/packages/Plugin.Maui.DebugOverlay/)

Available on [NuGet](http://www.nuget.org/packages/Plugin.Maui.DebugOverlay).

Install with the dotnet CLI: `dotnet add package Plugin.Maui.DebugOverlay`, or through the NuGet Package Manager in Visual Studio.

### Supported Platforms

| Platform | Minimum Version Supported |
|----------|---------------------------|
| iOS      | 11+                       |
| macOS    | 10.15+                    |
| Android  | 5.0 (API 21)              |
| Windows  | 11 and 10 version 1809+   |

## Usage

Enable the plugin in your `MauiProgram.cs` and provide your preferred color.

```csharp
.UseDeveloperRibbon(Colors.Orange)
```

For exmaple:

```csharp
public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseDeveloperRibbon(Colors.Orange)
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddTransient<MainPage>();

		return builder.Build();
	}
``` 

By default the ribbon shows only in Debug builds. To show it in Release with a small "BETA" label use:

```csharp
.UseDeveloperRibbon(Colors.Orange, enableInRelease: true)
```
Diagnostics are disabled in Release builds by default; set `enableDiagnostics: true` to enable them.

