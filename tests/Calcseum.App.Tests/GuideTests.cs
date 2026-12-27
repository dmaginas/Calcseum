using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Calcseum.Plugins;
using static Calcseum.Hp35.Plugin.Tests.WindowDriver;

namespace Calcseum.App.Tests;

/// <summary>docs/plugin-guide.md is true: REQ-11 to REQ-14 and REQ-24 of epic-publication-readiness.</summary>
public class GuideTests(GuideExample example) : IClassFixture<GuideExample>
{
    private const string Hp35 = "HP-35";
    private const string Test = "Test model";

    /// <summary>REQ-24.</summary>
    [Fact]
    public void OutputOfTheExampleHoldsOnlyItsOwnLibrary() =>
        Assert.Equal(
            ["Example.Plugin.dll"],
            Directory.GetFiles(example.Output, "*.dll", SearchOption.AllDirectories).Select(Path.GetFileName));

    /// <summary>REQ-11: the app finds it beside another model.</summary>
    [AvaloniaFact]
    public void AppFindsTheExample()
    {
        using var plugins = TemporaryFolder.WithHp35();
        plugins.AddFile(example.Library, "example");

        Assert.Equal(["Example", Hp35], FindNames(plugins));
        Assert.Contains("Example.ExampleModel: found, with the name \"Example\"", example.Check(plugins.Path));
    }

    /// <summary>REQ-13. The characters of the operations are the ones of the computer keyboard.</summary>
    [AvaloniaTheory]
    [InlineData("12+3=", "15")]
    [InlineData("12-3=", "9")]
    [InlineData("12*3=", "36")]
    [InlineData("12/3=", "4")]
    [InlineData("1+2*3=", "9")]
    [InlineData("1.5+.5=", "2")]
    [InlineData("3-5=", "-2")]
    [InlineData("2/3=", "0.66666667")]
    [InlineData("5+=", "5")]
    [InlineData("5=3+1=", "4")]
    [InlineData("0-.000000001=", "0")]
    [InlineData("12345678901", "1234567890")]
    [InlineData("9999999999+1=", "Error")]
    [InlineData("1/0=", "Error")]
    [InlineData("1/0=7+", "Error")]
    [InlineData("1/0=C", "0")]
    [InlineData("1/0=C12+3=", "15")]
    [InlineData("1/0=c12+3=", "15")]
    public void ExampleCalculatesByMouseAndByKeyboard(string keys, string display)
    {
        var mouse = OpenExample();
        foreach (var key in keys)
        {
            var label = key switch { '/' => "÷", '*' => "×", '-' => "−", 'c' => "C", _ => key.ToString() };
            Click(mouse, mouse.GetVisualDescendants().OfType<Button>().Single(button => label.Equals(button.Content)));
        }

        Assert.Equal(display, ReadDisplay(mouse));

        var keyboard = OpenExample();
        foreach (var key in keys)
        {
            Type(keyboard, key == 'C' ? Key.Delete : Key.None, key == 'C' ? null : key.ToString());
        }

        Assert.Equal(display, ReadDisplay(keyboard));
    }

    [AvaloniaFact]
    public void HeldComputerKeyCountsOnceUntilItGoesUp()
    {
        var window = OpenExample();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.None, "5");
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.None, "5");
        Assert.Equal("5", ReadDisplay(window));

        window.ContextMenu!.Open(window);
        Dispatcher.UIThread.RunJobs();
        window.ContextMenu.Close();
        window.KeyPress(Key.D5, RawInputModifiers.None, PhysicalKey.None, "5");
        Assert.Equal("55", ReadDisplay(window));
    }

    /// <summary>
    /// REQ-12. A type that belongs to an interface, such as <see cref="FileMenuEntry"/>, has no section of its own: its
    /// members are rows <c>`Type.Member`</c> in the table of the interface, and the values of an enum are named in the
    /// guide. The members that the compiler makes for a record or an enum need no explanation.
    /// </summary>
    [Fact]
    public void GuideExplainsEachMemberOfTheInterface()
    {
        var rows = ReadAllFirstColumns();
        foreach (var type in typeof(ICalculatorModel).Assembly.GetExportedTypes())
        {
            var members = type.GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Where(member => member is not ConstructorInfo and not MethodInfo { IsSpecialName: true }
                    and not FieldInfo { IsSpecialName: true }
                    && !member.IsDefined(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute)))
                .Select(member => member.Name)
                .ToList();

            if (type.IsEnum)
            {
                Assert.All(members, member => Assert.Contains($"`{type.Name}.{member}`", GuideExample.Guide));
            }
            else if (GuideExample.Guide.Split('\n').Contains("### " + type.Name))
            {
                Assert.Equal(
                    members.Select(member => $"`{member}`").Order(),
                    ReadFirstColumn("### " + type.Name).Where(row => !row.Contains('.', StringComparison.Ordinal)).Order());
            }
            else
            {
                Assert.Equal(
                    members.Select(member => $"`{type.Name}.{member}`").Order(),
                    rows.Where(row => row.StartsWith($"`{type.Name}.", StringComparison.Ordinal)).Order());
            }
        }
    }

    /// <summary>REQ-12: the versions of the app, in the table and in the files of the guide.</summary>
    [Fact]
    public void GuideNamesTheVersionsOfTheApp()
    {
        var app = XDocument.Load(Path.Combine(GuideExample.Repository, "src", "Calcseum.App", "Calcseum.App.csproj"));
        var avalonia = app.Descendants("PackageReference")
            .Single(package => (string?)package.Attribute("Include") == "Avalonia").Attribute("Version")!.Value;
        var framework = XDocument.Load(Path.Combine(GuideExample.Repository, "Directory.Build.props"))
            .Descendants("TargetFramework").Single().Value;

        Assert.Contains($"| .NET | {framework["net".Length..].Replace(".0", "")} | `{framework}` |", GuideExample.Guide);
        Assert.Contains($"| Avalonia | {avalonia} | `Version=\"{avalonia}\"` |", GuideExample.Guide);
        Assert.Contains($"- Avalonia {avalonia}:", GuideExample.Guide);
        foreach (var project in example.Files.Where(file => file.Key.EndsWith(".csproj", StringComparison.Ordinal)))
        {
            var content = XDocument.Parse(project.Value);
            Assert.Equal(framework, content.Descendants("TargetFramework").Single().Value);
            Assert.All(content.Descendants("PackageReference"), package => Assert.Equal(avalonia, package.Attribute("Version")!.Value));
        }
    }

    /// <summary>REQ-25: longer lines would not fit on a page of the PDF file.</summary>
    [Fact]
    public void LinesOfTheCodeFitOnAPage() =>
        Assert.All(
            Regex.Matches(GuideExample.Guide, "^```.*?^```$", RegexOptions.Multiline | RegexOptions.Singleline)
                .SelectMany(block => block.Value.Split('\n')),
            line => Assert.True(line.Length <= 110, line));

    /// <summary>REQ-14: the app skips the plugin and still finds the others, and the program Check shows the cause.</summary>
    [AvaloniaTheory]
    [MemberData(nameof(SkippingFaults))]
    public void FaultSkipsThePlugin(string fault)
    {
        using var plugins = TemporaryFolder.WithHp35("z-hp-35");
        var (names, causes) = CreateFault(fault, plugins);

        Assert.Equal(names, FindNames(plugins));
        var report = example.Check(plugins.Path);
        Assert.All(causes, cause => Assert.True(Regex.IsMatch(report, cause), $"{cause}\n{report}"));
        Assert.Contains("Hp35Model: found", report);
    }

    /// <summary>Each fault in the table of the guide.</summary>
    public static TheoryData<string> SkippingFaults => [.. ReadFirstColumn("## When the model does not appear")];

    private (string[] Names, string[] Causes) CreateFault(string fault, TemporaryFolder plugins)
    {
        switch (fault)
        {
            case "The library is directly in `plugins`, or deeper than one subfolder":
                plugins.AddFile(example.Library, "");
                plugins.AddFile(example.Library, "a/deeper");
                return ([Hp35], [@"Example\.Plugin\.dll\s+SKIPPED: It is directly", @"\\a\s+SKIPPED: No file"]);
            case "The name of the library does not end in `.Plugin.dll`":
                plugins.AddFile(example.Library, "a", "Example.dll");
                return ([Hp35], [@"\\a\s+SKIPPED: No file \*\.Plugin\.dll"]);
            case "The subfolder cannot be read":
                plugins.AddUnreadableFolder("a");
                return ([Hp35], [@"\\a\s+SKIPPED: System\.IO\.DirectoryNotFoundException"]);
            case "The file is not a .NET library, or it is damaged":
                plugins.Write("a", "Damaged.Plugin.dll", "This is not a library.");
                File.WriteAllBytes(
                    Path.Combine(plugins.AddFolder("b"), "Cut.Plugin.dll"), File.ReadAllBytes(example.Library)[..4000]);
                return ([Hp35], [@"Damaged\.Plugin\.dll\s+SKIPPED: System\.BadImageFormat", @"Cut\.Plugin\.dll\s+SKIPPED: System\.BadImageFormat"]);
            case "The library is only for another kind of processor":
                AddChangedExample(plugins, "Only_32", (library, headers, _) => library[headers.CorHeaderStartOffset + 16] |= (byte)CorFlags.Requires32Bit);
                return ([Hp35], [@"Only_32\.Plugin\.dll\s+SKIPPED: [^\n]*The assembly architecture is not compatible"]);
            case "The library needs a newer .NET or a newer Avalonia than the app has":
                AddChangedExample(plugins, "NewDotN", (library, _, metadata) => RaiseReference(library, metadata, "System.Runtime"));
                AddChangedExample(plugins, "NewAval", (library, _, metadata) => RaiseReference(library, metadata, "Avalonia.Base"));
                return ([Hp35], ["'System.Runtime, Version=99", "'Avalonia.Base, Version=99"]);
            case "A library that the plugin needs is missing":
                plugins.AddPluginWithoutItsLibrary("a", "Incomplete.Plugin");
                return ([Hp35], ["SKIPPED: [^\n]*(\n[^\n]*)*'Incomplete.Plugin.Engine"]);
            case "Another library with the same name is loaded already":
                plugins.AddTestPlugin("a");
                plugins.AddDerivedTestPlugin("b", "Same.Plugin");
                plugins.AddDerivedTestPlugin("c", "Same.Plugin");
                return ([Hp35, Test], ["SKIPPED: System.IO.FileLoadException[^\n]*same name"]);
            case "No class implements `ICalculatorModel`, or the class is abstract":
                plugins.AddFile(typeof(Calcseum.Hp35.Hp35Key).Assembly.Location, "a", "Engine.Plugin.dll");
                plugins.AddTestPlugin("b");
                return ([Hp35, Test], [
                    @"Engine\.Plugin\.dll\s+SKIPPED: No class", "AbstractModel: SKIPPED: It is abstract", "ModelWithoutClass: SKIPPED: It is"]);
            case "The model has no public constructor without parameters":
                plugins.AddTestPlugin("a");
                return ([Hp35, Test], [
                    "ModelWithParameter: SKIPPED: System.MissingMethod", "ModelWithPrivateConstructor: SKIPPED: System.MissingMethod"]);
            case "The constructor throws an exception":
                plugins.AddTestPlugin("a");
                return ([Hp35, Test], ["FailingModel: SKIPPED: [^\n]*(\n[^\n]*)?This model always fails"]);
            case "`Name` is empty, or throws an exception":
                plugins.AddTestPlugin("a");
                return ([Hp35, Test], ["ModelWithEmptyName: SKIPPED: Its name is empty", "ModelWithFailingName: SKIPPED: [^\n]*This name always fails"]);
            case "Another model has the same name":
                plugins.AddTestPlugin("a");
                plugins.AddDerivedTestPlugin("b", "Derived.Plugin");
                return ([Hp35, Test], ["DerivedModel: SKIPPED: Another model has the name \"Test model\""]);
            default:
                throw new ArgumentException($"The guide lists a fault that has no test: {fault}");
        }
    }

    /// <summary>The name has 7 letters, like Example. With the old one, the example could already be loaded.</summary>
    private void AddChangedExample(TemporaryFolder plugins, string name, Action<byte[], PEHeaders, MetadataReader> change)
    {
        var library = File.ReadAllBytes(example.Library);
        using var reader = new PEReader(new MemoryStream(library));
        change(library, reader.PEHeaders, reader.GetMetadataReader());
        Encoding.UTF8.GetBytes(name).CopyTo(library, library.AsSpan().IndexOf("\0Example.Plugin\0"u8) + 1);
        File.WriteAllBytes(Path.Combine(plugins.AddFolder(name), name + ".Plugin.dll"), library);
    }

    /// <summary>The library then asks for version 99 of another one, as if it was built with it.</summary>
    private static void RaiseReference(byte[] library, MetadataReader metadata, string name)
    {
        var row = metadata.AssemblyReferences
            .Single(reference => metadata.GetString(metadata.GetAssemblyReference(reference).Name) == name);
        using var reader = new PEReader(new MemoryStream(library));
        var version = reader.PEHeaders.MetadataStartOffset + metadata.GetTableMetadataOffset(TableIndex.AssemblyRef)
            + (MetadataTokens.GetRowNumber(row) - 1) * metadata.GetTableRowSize(TableIndex.AssemblyRef);
        library[version] = 99;
    }

    /// <summary>
    /// REQ-14: the app does not catch the exception, so it ends. The app reads <c>Outline</c> on each system, also
    /// without a real window.
    /// </summary>
    [AvaloniaTheory]
    [MemberData(nameof(EndingMembers))]
    public void ExceptionInTheMemberIsNotCaught(string member)
    {
        var failing = new ThrowingModel(member);
        Action use = member switch
        {
            "Name" => () => _ = Create(failing),
            "Outline" => () => Open(failing),
            "DrawingSize" or "StartHeight" or "CreateView" or "IsSoundOn" => () => Create(failing),
            "EngineLine" => () => OpenMenu(Open(failing)),
            "PressComputerKey" => () => Open(failing).KeyPress(Key.A, RawInputModifiers.None, PhysicalKey.None, "a"),
            "ReleaseComputerKey" => () => Type(Open(failing), Key.A, "a"),
            "ReleaseHeldKeys" => () => OpenMenu(Open(failing)),
            _ => throw new ArgumentException($"The guide lists a member that has no test: {member}"),
        };

        Assert.Equal(member, Assert.Throws<ThrowingModel.MemberException>(use).Message);
    }

    /// <summary>Each member in the table of the guide, without the marks for code.</summary>
    public static TheoryData<string> EndingMembers =>
        [.. ReadFirstColumn("## When the app ends").Select(member => member.Trim('`'))];

    /// <summary>REQ-14: the table holds each member of the interface.</summary>
    [Fact]
    public void GuideListsEachMemberThatEndsTheApp() =>
        Assert.Equal(
            new[] { nameof(ICalculatorModel), nameof(CalculatorView), nameof(ISoundSource) }
                .SelectMany(type => ReadFirstColumn("### " + type)).Order(),
            ReadFirstColumn("## When the app ends").Order());

    /// <summary>REQ-12: what the guide says about <c>Outline</c>.</summary>
    [AvaloniaFact]
    public void OutlineIgnoresFurtherFigures()
    {
        var size = new Size(300, 300);
        var withHole = Geometry.Parse("M 0,0 H 300 V 300 H 0 Z M 100,100 H 200 V 200 H 100 Z");

        Assert.Equal(
            WindowOutline.CreatePolygon(Geometry.Parse("M 0,0 H 300 V 300 H 0 Z"), size, size, 1),
            WindowOutline.CreatePolygon(withHole, size, size, 1));
    }

    /// <summary>The first column of each table of the guide, without the heads.</summary>
    private static List<string> ReadAllFirstColumns()
    {
        var lines = GuideExample.Guide.Split('\n');
        return lines
            .Where((line, index) => line.StartsWith('|') && index >= 2 && lines[index - 1].StartsWith('|')
                && lines[index - 2].StartsWith('|'))
            .Select(line => line.Split('|')[1].Trim())
            .ToList();
    }

    /// <summary>The first column of the first table after a heading, without the head of the table.</summary>
    private static List<string> ReadFirstColumn(string heading) =>
        GuideExample.Guide.Split('\n')
            .SkipWhile(line => line != heading)
            .SkipWhile(line => !line.StartsWith('|'))
            .TakeWhile(line => line.StartsWith('|'))
            .Skip(2)
            .Select(line => line.Split('|')[1].Trim())
            .ToList();

    private static IEnumerable<string> FindNames(TemporaryFolder plugins) =>
        PluginFolder.LoadModels(plugins.Path).Select(model => model.Name);

    private MainWindow OpenExample()
    {
        using var plugins = new TemporaryFolder();
        plugins.AddFile(example.Library, "example");
        return Open(Assert.Single(PluginFolder.LoadModels(plugins.Path)));
    }

    private static string? ReadDisplay(Window window) =>
        window.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Name == "Display").Text;

    private static void OpenMenu(Window window)
    {
        var place = new Point(window.Width / 2, window.Height / 2);
        window.MouseDown(place, MouseButton.Right);
        window.MouseUp(place, MouseButton.Right);
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>One member throws, but only once: after the test, the window still finishes its work.</summary>
    private sealed class ThrowingModel(string member) : ICalculatorModel
    {
        private bool _hasThrown;

        public string Name => Return("Name", "Throwing model");

        public Size DrawingSize => Return("DrawingSize", new Size(100, 100));

        public Geometry Outline => Return("Outline", Geometry.Parse("M 0,0 H 100 V 100 H 0 Z"));

        public double StartHeight => Return("StartHeight", 100.0);

        public CalculatorView CreateView() => Return("CreateView", new View(this));

        private T Return<T>(string name, T value)
        {
            if (name != member || _hasThrown)
            {
                return value;
            }

            _hasThrown = true;
            throw new MemberException(name);
        }

        public sealed class MemberException(string member) : Exception(member);

        private sealed class View(ThrowingModel model) : CalculatorView, ISoundSource
        {
            public override string EngineLine => model.Return("EngineLine", "Simulator");

            public bool IsSoundOn
            {
                get => true;
                set => model.Return("IsSoundOn", value);
            }

            public override void PressComputerKey(KeyEventArgs e) => model.Return("PressComputerKey", 0);

            public override void ReleaseComputerKey(KeyEventArgs e) => model.Return("ReleaseComputerKey", 0);

            public override void ReleaseHeldKeys() => model.Return("ReleaseHeldKeys", 0);
        }
    }
}
