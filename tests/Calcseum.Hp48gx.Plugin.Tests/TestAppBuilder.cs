using Avalonia;
using Avalonia.Headless;
using Calcseum.Hp48gx.Plugin.Tests;

[assembly: AvaloniaTestApplication(typeof(TestAppBuilder))]

namespace Calcseum.Hp48gx.Plugin.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App.App>()
            .UseSkia() // Real drawing: LookTests reads the pixels.
            .UseHarfBuzz()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}
