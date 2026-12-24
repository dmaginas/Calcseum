using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using Calcseum.Test.Plugin;

namespace Calcseum.App.Tests;

/// <summary>A folder plugins or a profile for one test.</summary>
internal sealed class TemporaryFolder : IDisposable
{
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Calcseum-");

    public string Path => _folder.FullName;

    /// <summary>A folder with the plugin of the HP-35 as the build of the app creates it.</summary>
    public static TemporaryFolder WithHp35(string subfolder = "hp-35")
    {
        var folder = new TemporaryFolder();
        foreach (var file in Directory.GetFiles(System.IO.Path.Combine(PluginFolder.DefaultPath, "hp-35")))
        {
            folder.AddFile(file, subfolder);
        }

        return folder;
    }

    /// <summary>A folder with the plugin of the HP-35 and the one of the test model.</summary>
    public static TemporaryFolder WithBothModels()
    {
        var folder = WithHp35();
        folder.AddTestPlugin();
        return folder;
    }

    public void AddTestPlugin(string subfolder = "test-model") =>
        AddFile(System.IO.Path.Combine(AppContext.BaseDirectory, "Calcseum.Test.Plugin.dll"), subfolder);

    /// <summary>A library of its own whose model has the same name as the test model.</summary>
    public void AddDerivedTestPlugin(string subfolder, string library)
    {
        var assembly = new PersistedAssemblyBuilder(new AssemblyName(library), typeof(object).Assembly);
        assembly.DefineDynamicModule(library)
            .DefineType("DerivedModel", TypeAttributes.Public | TypeAttributes.Class, typeof(TestModel))
            .CreateType();
        assembly.Save(System.IO.Path.Combine(AddFolder(subfolder), library + ".dll"));
    }

    /// <summary>A plugin whose model derives from a class in another library, which is not beside it.</summary>
    public void AddPluginWithoutItsLibrary(string subfolder, string library)
    {
        var engine = new PersistedAssemblyBuilder(new AssemblyName(library + ".Engine"), typeof(object).Assembly);
        var baseModel = engine.DefineDynamicModule("Engine")
            .DefineType("BaseModel", TypeAttributes.Public | TypeAttributes.Class, typeof(TestModel));
        var constructor = baseModel.DefineDefaultConstructor(MethodAttributes.Public);
        var assembly = new PersistedAssemblyBuilder(new AssemblyName(library), typeof(object).Assembly);
        var model = assembly.DefineDynamicModule(library)
            .DefineType("IncompleteModel", TypeAttributes.Public | TypeAttributes.Class, baseModel);
        var code = model.DefineConstructor(MethodAttributes.Public, CallingConventions.Standard, []).GetILGenerator();
        code.Emit(OpCodes.Ldarg_0);
        code.Emit(OpCodes.Call, constructor);
        code.Emit(OpCodes.Ret);
        baseModel.CreateType();
        model.CreateType();
        assembly.Save(System.IO.Path.Combine(AddFolder(subfolder), library + ".dll"));
    }

    /// <summary>A link to a folder that does not exist: Windows lists it, but nobody can read it.</summary>
    public void AddUnreadableFolder(string subfolder)
    {
        var link = System.IO.Path.Combine(Path, subfolder);
        using var process = Process.Start(new ProcessStartInfo("cmd.exe", $"/c mklink /J \"{link}\" \"{link}-missing\"")
        {
            CreateNoWindow = true,
            RedirectStandardOutput = true,
        })!;
        process.WaitForExit();
        Assert.Equal(0, process.ExitCode);
    }

    public string AddFolder(string subfolder) => Directory.CreateDirectory(System.IO.Path.Combine(Path, subfolder)).FullName;

    public void Write(string subfolder, string name, string text) =>
        File.WriteAllText(System.IO.Path.Combine(AddFolder(subfolder), name), text);

    /// <summary>"" stands for the folder plugins itself.</summary>
    public void AddFile(string file, string subfolder, string? name = null) =>
        File.Copy(file, System.IO.Path.Combine(AddFolder(subfolder), name ?? System.IO.Path.GetFileName(file)));

    public void Dispose()
    {
        try
        {
            _folder.Delete(recursive: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Windows keeps a loaded library until the tests end.
        }
    }
}
