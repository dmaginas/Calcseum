using Avalonia;
using Avalonia.Headless;
using Calcseum.Hp35.Plugin.Tests;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

namespace Calcseum.Hp35.Plugin.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App.App>()
            .UseSkia() // Real drawing: LookTests reads the pixels.
            .UseHarfBuzz()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}
