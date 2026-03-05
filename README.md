# DynamicBackground

A small .NET MAUI sample app that generates a dynamic blurred background image at runtime using SkiaSharp.

Purpose: This repository demonstrates how to use `SkiaSharp` to draw a dynamic, procedural background image and apply it as the background of a `ContentPage` in a .NET MAUI app.

## What it does
- Draws soft, overlapping blurred shapes and encodes them into a PNG at runtime.
- The generated image is used as the page background and is regenerated when the page size changes.
- Main implementation: `MainPage.xaml.cs` (uses `SkiaSharp` APIs).

## Requirements
- .NET 10 SDK
- .NET MAUI workload installed (`dotnet workload install maui`)
- Visual Studio 2022/2026 (MAUI support) or the `dotnet` CLI with appropriate mobile/desktop targets
- NuGet packages used: `SkiaSharp`, `SkiaSharp.Views.Maui` (restore via NuGet)

## Build & run
- Open the solution in Visual Studio, restore NuGet packages and run on the desired target (Android, iOS, Windows).
- Or use the CLI:

  ```
  dotnet restore
  dotnet build
  ```

  Use Visual Studio or `dotnet` with appropriate target/framework/duration to run on devices or emulators.

## Notes for developers
- The procedural background generation is implemented in `MainPage.xaml.cs` in the `GenerateBackgroundImage` and `DrawAbstractShapes` methods.
- The generation uses the page `Width`/`Height`. If those are zero the code falls back to default dimensions.
- Tweak color ranges, blur sizes, and number of shapes in `DrawAbstractShapes` to change the visual style.

## License
This project is licensed under the MIT License - see the `LICENSE` file for details.
