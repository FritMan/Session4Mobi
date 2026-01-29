using Avalonia.Controls;
using System.IO;
using static AvaloniaApplication10.Classes.Helper;

namespace AvaloniaApplication10.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
       MainMainControl = MainFrame;
        MainMainControl.Content = new MenuPage();
        ExitBtn.Click += ExitBtn_Click;
 
    }

    private void ExitBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        ExitFlag = true;
        MainMainControl.Content = new MenuPage();
    }
}