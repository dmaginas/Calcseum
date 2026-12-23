using Avalonia.Controls;

namespace Calcseum.App;

/// <summary>Tells why the app cannot show a calculator. The app ends when it is closed.</summary>
public sealed partial class MessageWindow : Window
{
    public MessageWindow(string message)
    {
        InitializeComponent();
        Message.Text = message;
        CloseButton.Click += (_, _) => Close();
    }
}
