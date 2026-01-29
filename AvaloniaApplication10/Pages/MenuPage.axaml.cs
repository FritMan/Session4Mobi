using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.IO;
using System.Linq;
using static AvaloniaApplication10.Classes.Helper;

namespace AvaloniaApplication10;

public partial class MenuPage : UserControl
{
    public MenuPage()
    {
        InitializeComponent();
        AuthBtn.Click += AuthBtn_Click;
        RegBtn.Click += RegBtn_Click;
    }

    private void RegBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainMainControl.Content = new RegUserPage();
    }

    private void AuthBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainMainControl.Content = new AuthPage();
    }
}