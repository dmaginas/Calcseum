using Avalonia.Controls;

namespace Calcseum.App;

/// <summary>
/// Tells the user why something did not work: why the app cannot show a calculator, or why an entry of the menu was
/// refused. The user closes it; if it is the only window of the app, the app ends with it.
/// </summary>
public sealed partial class MessageWindow : Window
{
    public MessageWindow(string message)
    {
        InitializeComponent();
        Message.Text = message;
        CloseButton.Click += (_, _) => Close();
    }
}
