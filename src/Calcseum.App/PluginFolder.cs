using System.Reflection;
using Calcseum.Plugins;

namespace Calcseum.App;

/// <summary>Finds the calculator models in the files <c>*.Plugin.dll</c> of a folder.</summary>
public static class PluginFolder
{
    public static string DefaultPath { get; } = Path.Combine(AppContext.BaseDirectory, "plugins");

    /// <summary>The models by name. Of two models with the same name, the one in the first file by name counts.</summary>
    public static IReadOnlyList<ICalculatorModel> LoadModels(string path)
    {
        if (!Directory.Exists(path))
        {
            return [];
        }

        return Directory.GetFiles(path, "*.Plugin.dll")
            .Order(StringComparer.OrdinalIgnoreCase)
            .SelectMany(FindModelTypes)
            .Select(CreateModel)
            .OfType<ICalculatorModel>()
            .DistinctBy(model => model.Name, StringComparer.OrdinalIgnoreCase)
            .OrderBy(model => model.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>A plugin can fail in any way; the others must still work.</summary>
    private static IReadOnlyList<Type> FindModelTypes(string file)
    {
        try
        {
            return Assembly.LoadFrom(file).GetTypes()
                .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(typeof(ICalculatorModel)))
                .ToList();
        }
        catch (Exception)
        {
            return [];
        }
    }

    private static ICalculatorModel? CreateModel(Type type)
    {
        try
        {
            var model = (ICalculatorModel?)Activator.CreateInstance(type);
            return string.IsNullOrWhiteSpace(model?.Name) ? null : model;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
