# Write a calculator for Calcseum

This guide leads you from an empty folder to a calculator that appears in the menu of Calcseum. You write it as a plugin: a .NET library that the app finds and loads. Nothing in Calcseum itself has to change for it.

The guide contains the whole source of a small calculator with the name "Example". Build it first, then change it into your own.

- [What you need](#what-you-need)
- [Build the example](#build-the-example)
- [The files of the example](#the-files-of-the-example)
- [The rules for names and places](#the-rules-for-names-and-places)
- [The members of the interface](#the-members-of-the-interface)
- [Libraries](#libraries)
- [When the model does not appear](#when-the-model-does-not-appear)
- [When the app ends](#when-the-app-ends)
- [Your responsibility](#your-responsibility)

## What you need

- Windows x64. Calcseum has a package only for Windows; this guide was not tried with a package for Linux or macOS.
- The zip file `Calcseum-win-x64.zip` from the [latest release](https://github.com/dmaginas/Calcseum/releases/latest).
- The [.NET 10 SDK](https://dotnet.microsoft.com/download).
- Access to [nuget.org](https://www.nuget.org) for the first build. It downloads Avalonia, the library for the user interface.

The packaged app uses these versions, and your plugin has to be built for them:

| Part | Version | In the project file |
|---|---|---|
| .NET | 10 | `net10.0` |
| Avalonia | 12.2.2 | `Version="12.2.2"` |

The folder `plugin-interface` of the zip file is for authors. The app does not need it.

| File | Content |
|---|---|
| `Calcseum.Plugins.dll` | The interface between the app and a plugin |
| `Calcseum.Plugins.xml` | Its documentation, which your editor shows while you write |
| `plugin-guide.md`, `plugin-guide.pdf` | This guide |

## Build the example

Create an empty folder for your work, outside of the repository of Calcseum. Unpack the zip file there into a subfolder `Calcseum`, and add two more subfolders: `Example` for the calculator, and `Check` for a small program that helps when something is wrong.

```text
my-work
├── Calcseum
│   ├── Calcseum.exe
│   ├── plugin-interface
│   └── plugins
├── Check
│   ├── Check.csproj
│   └── Program.cs
└── Example
    ├── Example.Plugin.csproj
    ├── ExampleCalculator.cs
    ├── ExampleModel.cs
    └── ExampleView.cs
```

Copy the files from the section [The files of the example](#the-files-of-the-example), and `Check` from [When the model does not appear](#when-the-model-does-not-appear). Take the text from `plugin-guide.md` if you can: some programs lose the spaces at the start of a line when you copy from a PDF file.

Then run these commands with PowerShell in the folder `my-work`:

```powershell
dotnet build Example -c Release
New-Item -ItemType Directory -Force Calcseum\plugins\example
Copy-Item Example\bin\Release\net10.0\*.dll Calcseum\plugins\example
Calcseum\Calcseum.exe --model Example
```

The example appears, and it is in the menu that a right click opens. Try `12 + 3 =` with the mouse and with the computer keyboard. Enter or `=` is equals, and `c`, Delete, or Backspace is C.

After each change, close the app and repeat the commands. The app looks for plugins only when it starts, and Windows does not replace a library that is in use.

If you change the name of the library, delete the old `*.Plugin.dll` in both places: in the output folder `Example\bin\Release\net10.0` and in your subfolder of `plugins`. The build and `Copy-Item` leave it there. The app would still load it, and if its model has the same name as the new one, it can show the old model.

## The files of the example

The example has digits, a decimal point, the four basic operations, equals, and C. It calculates in the order in which you press the keys. A division by zero shows `Error`, and C clears it.

### The project

`ExcludeAssets="runtime"` and `<Private>false</Private>` leave out the libraries that the app supplies; see [Libraries](#libraries). If Calcseum is in another place, change `CalcseumFolder`.

**File `Example/Example.Plugin.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <RootNamespace>Example</RootNamespace>
    <CalcseumFolder>..\Calcseum</CalcseumFolder>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Avalonia" Version="12.2.2" ExcludeAssets="runtime" />
    <Reference Include="Calcseum.Plugins">
      <HintPath>$(CalcseumFolder)\plugin-interface\Calcseum.Plugins.dll</HintPath>
      <Private>false</Private>
    </Reference>
  </ItemGroup>
</Project>
```

### The model

The model tells the app the name, the size, and the outline, and it creates the view.

**File `Example/ExampleModel.cs`**

```csharp
using Avalonia;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Example;

/// <summary>What the app has to know about the calculator before it shows it.</summary>
public sealed class ExampleModel : ICalculatorModel
{
    public string Name => "Example";

    public Size DrawingSize { get; } = new(700, 505);

    /// <summary>A rectangle with round corners.</summary>
    public Geometry Outline { get; } = Geometry.Parse(
        "M 40,0 H 660 A 40,40 0 0 1 700,40 V 465 A 40,40 0 0 1 660,505 " +
        "H 40 A 40,40 0 0 1 0,465 V 40 A 40,40 0 0 1 40,0 Z");

    public double StartHeight => 360;

    public CalculatorView CreateView() => new ExampleView(Outline);
}
```

### The view

The view draws the calculator and receives the mouse and the computer keyboard.

**File `Example/ExampleView.cs`**

```csharp
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Calcseum.Plugins;

namespace Example;

/// <summary>Draws the calculator and passes the mouse and the computer keyboard to it.</summary>
public sealed class ExampleView : CalculatorView
{
    /// <summary>The keys as they lie on the case. The last one, equals, is two keys wide.</summary>
    private static readonly string[] Rows = ["789C/*", "456.-+", "1230="];

    private readonly ExampleCalculator _calculator = new();
    private readonly Dictionary<char, Button> _buttons = [];

    /// <summary>The keys that are down on the computer keyboard.</summary>
    private readonly Dictionary<Key, Button> _heldKeys = [];

    private readonly TextBlock _display = new()
    {
        Name = "Display",
        Text = "0",
        FontSize = 48,
        Foreground = Brushes.MidnightBlue,
        TextAlignment = TextAlignment.Right,
        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
        Margin = new Thickness(15, 0),
    };

    public ExampleView(Geometry outline)
    {
        // A click on the case goes through to the window, which the user moves with it.
        Children.Add(new Avalonia.Controls.Shapes.Path
        {
            Data = outline,
            Fill = Brushes.MidnightBlue,
            IsHitTestVisible = false,
        });

        var frame = new Border
        {
            Background = Brushes.Honeydew,
            CornerRadius = new CornerRadius(20),
            Child = _display,
            IsHitTestVisible = false,
        };
        Place(frame, new Rect(40, 40, 620, 90));

        for (var row = 0; row < Rows.Length; row++)
        {
            for (var column = 0; column < Rows[row].Length; column++)
            {
                AddKey(Rows[row][column], 40 + column * 105, 160 + row * 105);
            }
        }
    }

    public override string EngineLine => "Simulator";

    public override void PressComputerKey(KeyEventArgs e)
    {
        if (FindCharacter(e) is not { } character || !_buttons.TryGetValue(character, out var button))
        {
            return;
        }

        e.Handled = true;
        if (_heldKeys.TryAdd(e.Key, button)) // The system repeats a held key, but it counts once.
        {
            button.Opacity = 0.6;
            Press(character);
        }
    }

    public override void ReleaseComputerKey(KeyEventArgs e)
    {
        if (_heldKeys.Remove(e.Key, out var button))
        {
            button.Opacity = 1;
        }
    }

    public override void ReleaseHeldKeys()
    {
        foreach (var button in _heldKeys.Values)
        {
            button.Opacity = 1;
        }

        _heldKeys.Clear();
    }

    private void AddKey(char character, double x, double y)
    {
        var button = new Button
        {
            Content = character switch { '/' => "÷", '*' => "×", '-' => "−", _ => character.ToString() },
            FontSize = 40,
            Foreground = Brushes.White,
            Background = char.IsDigit(character) || character == '.' ? Brushes.SteelBlue : Brushes.Teal,
            CornerRadius = new CornerRadius(20),
            HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Center,
            ClickMode = ClickMode.Press,
            Focusable = false, // Otherwise a clicked button would take Enter and Space for itself.
        };
        button.Click += (_, _) => Press(character);
        _buttons.Add(character, button);
        Place(button, new Rect(x, y, character == '=' ? 200 : 95, 95));
    }

    private void Place(Control control, Rect area)
    {
        control.Width = area.Width;
        control.Height = area.Height;
        SetLeft(control, area.X);
        SetTop(control, area.Y);
        Children.Add(control);
    }

    private void Press(char character)
    {
        _calculator.Press(character);
        _display.Text = _calculator.Display;
    }

    /// <summary>The typed character counts, because its key depends on the keyboard layout.</summary>
    private static char? FindCharacter(KeyEventArgs e)
    {
        if ((e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Alt | KeyModifiers.Meta)) != 0)
        {
            return null;
        }

        return e.Key switch
        {
            Key.Enter => '=',
            Key.Delete or Key.Back => 'C',
            _ => e.KeySymbol switch
            {
                "," => '.',
                "c" => 'C',
                { Length: 1 } symbol => symbol[0],
                _ => null,
            },
        };
    }
}
```

### The calculation

The calculation knows nothing about the drawing, so you can test it alone.

**File `Example/ExampleCalculator.cs`**

```csharp
using System.Globalization;

namespace Example;

/// <summary>Calculates in the order in which the keys are pressed.</summary>
public sealed class ExampleCalculator
{
    private const string Error = "Error";
    private const int MostDigits = 10;
    private const int Decimals = 8;
    private const decimal Limit = 10_000_000_000;

    private decimal _result;

    /// <summary>The operation that waits for its second number, or '=' if none does.</summary>
    private char _operation = '=';

    /// <summary>The number that is being typed, or nothing after an operation or equals.</summary>
    private string _entry = "0";

    public string Display { get; private set; } = "0";

    /// <summary>Presses a key: a digit, or one of the characters . + - * / = C</summary>
    public void Press(char key)
    {
        if (key == 'C')
        {
            _operation = '=';
            Display = _entry = "0";
        }
        else if (Display == Error)
        {
            // Only C works after an error.
        }
        else if (key == '.' || char.IsAsciiDigit(key))
        {
            Enter(key);
        }
        else
        {
            Calculate();
            _operation = key;
        }
    }

    private void Enter(char key)
    {
        if (key == '.')
        {
            _entry = _entry.Length == 0 ? "0." : _entry.Contains('.') ? _entry : _entry + key;
        }
        else if (_entry is "" or "0")
        {
            _entry = key.ToString();
        }
        else if (_entry.Count(char.IsAsciiDigit) < MostDigits)
        {
            _entry += key;
        }

        Display = _entry;
    }

    /// <summary>Finishes the operation that waits, if its second number is there.</summary>
    private void Calculate()
    {
        if (_entry.Length == 0)
        {
            return;
        }

        var number = decimal.Parse(_entry, CultureInfo.InvariantCulture);
        _entry = "";
        if (_operation == '/' && number == 0)
        {
            Display = Error;
            return;
        }

        _result = Math.Round(_operation switch
        {
            '+' => _result + number,
            '-' => _result - number,
            '*' => _result * number,
            '/' => _result / number,
            _ => number,
        }, Decimals);
        Display = Math.Abs(_result) < Limit
            ? _result.ToString("0.########", CultureInfo.InvariantCulture)
            : Error;
    }
}
```

## The rules for names and places

The app looks for models once, when it starts.

- **Subfolder:** each plugin has a subfolder of its own in the folder `plugins` beside `Calcseum.exe`. The app looks only there, not directly in `plugins` and not deeper. Any name works; the models of Calcseum use the name of the model in lower case, for example `plugins\example`.
- **Library:** the name of the file ends in `.Plugin.dll`, for example `Example.Plugin.dll`. The app ignores all other files in its search, so libraries that your plugin needs can lie beside it.
- **Name of the library:** choose one that nobody else uses, for example with your own name in front: `Somebody.Example.Plugin`. The app can load only one library with the same name, also if the two are in different subfolders. This counts for each library that you bring: if two plugins bring one with the same name, both use the one that was loaded first, and that can be the wrong one for yours. After a change of the name, delete the old library; see [Build the example](#build-the-example).
- **Class:** each class in the library that implements `ICalculatorModel`, is not abstract, and has a public constructor without parameters is a model. A library can contain several models.
- **Name of the model:** the property `Name` stands in the menu and after `--model` on the command line. It must not be empty. Upper and lower case do not count. If two models have the same name, the app shows only the one whose subfolder comes first in the alphabet.

## The members of the interface

The app calls all members on the thread of the user interface. It waits for each of them, so a long calculation stops the whole app.

### ICalculatorModel

The app creates one object of each model at each start, also of the models that it does not show. Keep the constructor short.

| Member | When the app uses it | What it expects |
|---|---|---|
| `Name` | At the start, for the menu, for `--model`, and to remember the model shown last | A text that is not empty and never changes |
| `DrawingSize` | When it shows the model, and at each change of the size | The width and the height of the drawing, both larger than 0. The unit is your choice; the app scales the drawing to the window. It must not change |
| `Outline` | When it shows the model, and at each change of the size, on each system | One closed figure in the units of `DrawingSize`. It must not be null. Only on Windows, the app cuts the window to it; clicks outside of it reach the program behind. It ignores further figures, so there are no holes |
| `StartHeight` | When it shows the model, for `Reset size` in the menu, and as the limit for the smallest size, which is half of it | The height of the window at the start, larger than 0, in pixels at a Windows scaling of 100 %. The width follows from `DrawingSize`. The app makes the window smaller if the screen has no room for it |
| `CreateView` | Each time when the user chooses another model than the one shown, and at the start for the first one | A new view of a calculator that is switched on and has no earlier numbers. A model that keeps its memory in a file of its own can go on from there instead, also switched off. Never return the same view twice |

### CalculatorView

The base class of your view. It is a `Canvas` of Avalonia: add your controls to `Children` and place them in the units of `DrawingSize`. The app sets `Width` and `Height` of the view to `DrawingSize`.

| Member | When the app uses it | What it expects |
|---|---|---|
| `EngineLine` | Each time when the menu opens | One short line about what calculates, for example `Simulator`. It must not be null. It can change |
| `PressComputerKey` | When a computer key goes down, and again and again while it is held | Find the key of the calculator in `e.KeySymbol` or `e.Key`, press it, and set `e.Handled` to true if you used it. Decide what a repeated key does |
| `ReleaseComputerKey` | When a computer key goes up | Release the key of the calculator. It can be a key that you do not know |
| `ReleaseHeldKeys` | When the menu opens, and when another window becomes active: then the app cannot hear any more when a key goes up | Release all keys that are held. Often there is none |

The mouse belongs to the controls of your view. These rules help:

- A left click that no control handles moves the window. A `Button` handles its clicks; a control of your own sets `e.Handled` to true in `PointerPressed`. Set `IsHitTestVisible` to false for parts that are only drawn.
- A right click opens the menu, and the mouse wheel with Ctrl changes the size. Leave both to the app.
- Set `Focusable` to false for your controls. Otherwise a clicked control can take keys for itself.
- When the user chooses another model, the app removes your view and does not use it again. Stop timers and sounds then, for example in `OnDetachedFromVisualTree`.

### ISoundSource

Only a view that makes sounds implements this interface, in addition to `CalculatorView`. Then the menu has the entry `Sound`.

| Member | When the app uses it | What it expects |
|---|---|---|
| `IsSoundOn` | The app sets it after `CreateView`, before it shows the view, and each time when the user chooses `Sound` | While it is false, nothing is heard, and everything else stays the same. Start with true |

### IMenuEntrySource

Only a view that offers entries of its own in the menu implements this interface, in addition to `CalculatorView`. The app shows them below the line about the engine, in their order. Each entry is a `MenuEntry` of one of three kinds. A `FileMenuEntry` works with a file: the app shows a file selection, and passes the chosen file to the entry. If the user cancels, the app calls nothing. A `CommandMenuEntry` runs as soon as the user chooses it, without a file selection. A `SubmenuEntry` opens further entries of these kinds.

| Member | When the app uses it | What it expects |
|---|---|---|
| `MenuEntries` | Once, when it shows the view | A list of `MenuEntry`, which can be empty. It must not change |
| `MenuEntry.Header` | In the menu | The text of the entry, for example `Load object…` |
| `FileMenuEntry.Kind` | When the user chooses the entry | `FileMenuKind.Open` shows a selection of a file to open, `FileMenuKind.Save` one of a place to save, without a suggested name |
| `FileMenuEntry.Run` | With the local path of the chosen file | A task that gives null if all went well, or a reason that the app shows in a message that the user closes. Read and write the file yourself |
| `CommandMenuEntry.Run` | When the user chooses the entry | A task that gives null if all went well, or a reason that the app shows in a message that the user closes |
| `SubmenuEntry.Entries` | Once, when it shows the view | The entries of the submenu in their order, which can be submenus too. It must not change |

## Libraries

The app supplies these libraries. They must not be in your subfolder of `plugins`:

- `Calcseum.Plugins.dll`
- Avalonia 12.2.2: all files that begin with `Avalonia`, and the libraries that it needs, among them `SkiaSharp.dll`, `HarfBuzzSharp.dll`, and `MicroCom.Runtime.dll`
- .NET 10 without the parts for Windows Forms and WPF

The project of the example leaves them out in two ways: `ExcludeAssets="runtime"` for the package Avalonia, and `<Private>false</Private>` for `Calcseum.Plugins.dll`. Its output folder contains only one library, `Example.Plugin.dll`.

If your plugin needs another package from nuget.org, add this line to the `PropertyGroup` of the project. The build then also puts the libraries of that package into the output folder, and `Copy-Item` takes them along:

```xml
<CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies>
```

`Copy-Item` with `*.dll` leaves out subfolders. Some packages bring libraries that are not written for .NET, and the build puts them into the subfolder `runtimes`. Copy the ones for Windows x64 directly beside your plugin; the app does not find them in a copied folder `runtimes`:

```powershell
Copy-Item Example\bin\Release\net10.0\runtimes\win-x64\native\*.dll Calcseum\plugins\example
```

This was tried in the packaged app with the package `Microsoft.Data.Sqlite`. Packages that put other files into `runtimes` were not tried.

## When the model does not appear

The app skips a plugin that it cannot use, without a message, so that the other models still work. These are the causes:

| Fault | What to do |
|---|---|
| The library is directly in `plugins`, or deeper than one subfolder | Put it into a subfolder of its own |
| The name of the library does not end in `.Plugin.dll` | Change the name of the project, or set `AssemblyName` in it |
| The subfolder cannot be read | Check your permissions, and whether it is a link to a missing folder |
| The file is not a .NET library, or it is damaged | Build and copy it again |
| The library is only for another kind of processor | Remove `PlatformTarget` from the project |
| The library needs a newer .NET or a newer Avalonia than the app has | Use the versions from [What you need](#what-you-need) |
| A library that the plugin needs is missing | Copy all libraries of the output folder, and see [Libraries](#libraries) |
| Another library with the same name is loaded already | Choose another name for your library |
| No class implements `ICalculatorModel`, or the class is abstract | Write a class that does and is not abstract |
| The model has no public constructor without parameters | Add one |
| The constructor throws an exception | Correct it. The values of fields and properties belong to the constructor |
| `Name` is empty, or throws an exception | Return a name |
| Another model has the same name | Choose another name for the model |

If one class of a library cannot be loaded, for example because of a missing library, the app skips all models of this library.

### Find the cause

The program `Check` looks for models in the same way as the app, and it says what it finds and what it skips, with the exception. You do not need to change the app for it.

**File `Check/Check.csproj`**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <CalcseumFolder>..\Calcseum</CalcseumFolder>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Avalonia.Desktop" Version="12.2.2" />
    <PackageReference Include="Avalonia.Themes.Fluent" Version="12.2.2" />
    <Reference Include="Calcseum.Plugins">
      <HintPath>$(CalcseumFolder)\plugin-interface\Calcseum.Plugins.dll</HintPath>
    </Reference>
  </ItemGroup>
</Project>
```

**File `Check/Program.cs`**

```csharp
using System.Reflection;
using Avalonia;
using Calcseum.Plugins;

namespace Check;

/// <summary>Looks for models in the same way as the app and says why it skips one.</summary>
internal static class Program
{
    private static readonly HashSet<string> Names = new(StringComparer.OrdinalIgnoreCase);

    [STAThread]
    private static void Main(string[] args)
    {
        // The app creates the models after the start of Avalonia.
        AppBuilder.Configure<Application>().UsePlatformDetect().SetupWithoutStarting();

        var plugins = Path.GetFullPath(args[0]);
        foreach (var file in Directory.GetFiles(plugins, "*.dll"))
        {
            Console.WriteLine($"{file}\n  SKIPPED: It is directly in the folder plugins.");
        }

        foreach (var folder in Directory.GetDirectories(plugins).Order(StringComparer.OrdinalIgnoreCase))
        {
            Console.WriteLine(folder);
            CheckFolder(folder);
        }
    }

    private static void CheckFolder(string folder)
    {
        try
        {
            var files = Directory.GetFiles(folder, "*.Plugin.dll");
            if (files.Length == 0)
            {
                Console.WriteLine("  SKIPPED: No file *.Plugin.dll is directly in this subfolder.");
            }

            foreach (var file in files.Order(StringComparer.OrdinalIgnoreCase))
            {
                CheckLibrary(file);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"  SKIPPED: {e}");
        }
    }

    private static void CheckLibrary(string file)
    {
        Console.WriteLine($"  {Path.GetFileName(file)}");
        try
        {
            var models = Assembly.LoadFrom(file).GetTypes()
                .Where(type => !type.IsInterface && type.IsAssignableTo(typeof(ICalculatorModel)))
                .ToList();
            if (models.Count == 0)
            {
                Console.WriteLine("    SKIPPED: No class implements ICalculatorModel.");
            }

            models.ForEach(CheckModel);
        }
        catch (Exception e)
        {
            Console.WriteLine($"    SKIPPED: {e}");
        }
    }

    private static void CheckModel(Type type)
    {
        if (!type.IsClass || type.IsAbstract)
        {
            Console.WriteLine($"    {type}: SKIPPED: It is abstract or not a class.");
            return;
        }

        try
        {
            var name = ((ICalculatorModel)Activator.CreateInstance(type)!).Name;
            Console.WriteLine($"    {type}: " + (
                string.IsNullOrWhiteSpace(name) ? "SKIPPED: Its name is empty."
                : !Names.Add(name) ? $"SKIPPED: Another model has the name \"{name}\"."
                : $"found, with the name \"{name}\""));
        }
        catch (Exception e)
        {
            Console.WriteLine($"    {type}: SKIPPED: {e}");
        }
    }
}
```

Run it in the folder `my-work`, with the folder `plugins` of the app:

```powershell
dotnet run --project Check -- Calcseum\plugins
```

For each subfolder it shows the models that it found, or `SKIPPED` and the cause. With the example, two of the lines are:

```text
  Example.Plugin.dll
    Example.ExampleModel: found, with the name "Example"
```

## When the app ends

After the start, the app does not catch the exceptions of a plugin. An exception in one of these members ends the whole app:

| Member | Remark |
|---|---|
| `Name` | Only if it throws after the app has read it once without an exception; before that, the app skips the model |
| `DrawingSize` | |
| `Outline` | On Windows also if it is null |
| `StartHeight` | |
| `CreateView` | Also if it returns null, and also for exceptions in the constructor of your view |
| `EngineLine` | Also if it is null |
| `PressComputerKey` | |
| `ReleaseComputerKey` | |
| `ReleaseHeldKeys` | |
| `IsSoundOn` | Only when the app sets it |

The same counts for your own code that Avalonia calls, for example the handlers of clicks and `Render` of your controls. A library that is missing can also show itself only here, when the first method that needs it runs. Catch what can go wrong, for example a file that you cannot read, and show an error in the display of the calculator.

A `DispatcherTimer` is different on Windows: an exception in its `Tick` does not end the app and appears nowhere. Only this timer stops. If something that moves or blinks stands still, catch the exception in `Tick` and write it with `Console.Error.WriteLine`; the way below then shows it.

### Find the cause

Start the app from PowerShell in the folder `my-work`, and send its error output into a file:

```powershell
Start-Process Calcseum\Calcseum.exe "--model Example" -Wait -RedirectStandardError error.txt
Get-Content error.txt
```

Repeat what ended the app. The file then contains the exception and the names of the methods that led to it. If the app ends normally, the file is empty.

The app remembers the model shown last and starts with it. If it ends again at each start, choose another model with `--model HP-35`, or remove your subfolder from `plugins`.

## Your responsibility

- **Place:** plugins of others live outside of the repository of Calcseum. Keep yours in a repository of your own, and offer it to others as a zip file with its subfolder.
- **Names, designs, and ROMs:** you answer for your plugin yourself. Check whether you may use the name, the logo, and the design of a calculator. Do not pass on a ROM or other firmware unless you have the right to do so.
- **Rights:** a plugin is a program. It runs inside of the app and with the same rights: it can read and change all files that the user can, and an error in it can end the app. Install only plugins that you trust, and tell your users what yours does.
