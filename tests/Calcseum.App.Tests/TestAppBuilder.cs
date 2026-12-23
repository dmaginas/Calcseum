using Avalonia;
using Avalonia.Headless;
using Calcseum.App.Tests;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

namespace Calcseum.App.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UseSkia() // Real drawing: LookTests reads the pixels.
            .UseHarfBuzz()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}
