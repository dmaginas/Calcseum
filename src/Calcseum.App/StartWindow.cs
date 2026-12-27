using Avalonia.Controls;
using Calcseum.Plugins;

namespace Calcseum.App;

/// <summary>Chooses what the app shows first: a calculator, or a message if there is none to show.</summary>
public static class StartWindow
{
    private const string ModelOption = "--model";

    /// <summary>The model of the first start.</summary>
    private const string FirstModel = "HP-35";

    /// <param name="fileChooser">The file selections for the entries of a model; the system's if null.</param>
    public static Window Create(
        IReadOnlyList<string> args,
        string pluginFolder,
        LastModelFile lastModel,
        SoundFile sound,
        IFileChooser? fileChooser = null)
    {
        var models = PluginFolder.LoadModels(pluginFolder);
        if (models.Count == 0)
        {
            return new MessageWindow($"Calcseum found no calculator model in the folder plugins:\n{pluginFolder}");
        }

        var option = args.Index().FirstOrDefault(arg => arg.Item == ModelOption, (Index: -1, Item: "")).Index;
        if (option < 0)
        {
            var start = Find(models, lastModel.Read()) ?? Find(models, FirstModel) ?? models[0];
            return new MainWindow(models, start, lastModel, sound, fileChooser ?? new StorageFileChooser());
        }

        var name = args.ElementAtOrDefault(option + 1);
        if (Find(models, name) is { } model)
        {
            return new MainWindow(models, model, lastModel, sound, fileChooser ?? new StorageFileChooser());
        }

        var problem = name is null ? $"The name of a model is missing after {ModelOption}." : $"There is no model \"{name}\".";
        return new MessageWindow($"{problem}\nAvailable models: {string.Join(", ", models.Select(m => m.Name))}");
    }

    private static ICalculatorModel? Find(IReadOnlyList<ICalculatorModel> models, string? name) =>
        models.FirstOrDefault(model => model.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}
