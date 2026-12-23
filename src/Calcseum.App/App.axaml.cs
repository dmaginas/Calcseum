using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Calcseum.App;

public sealed class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = StartWindow.Create(
                desktop.Args ?? [],
                PluginFolder.DefaultPath,
                new LastModelFile(LastModelFile.DefaultFolder),
                new SoundFile(LastModelFile.DefaultFolder));
        }

        base.OnFrameworkInitializationCompleted();
    }
}
