using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using static AvaloniaApplication10.Classes.Helper;

namespace AvaloniaApplication10;

public partial class RegUserPage : UserControl
{
    public RegUserPage()
    {
        InitializeComponent();
        OkBtn.Click += OkBtn_Click;
        BackBtn.Click += BackBtn_Click;
        UserSp.DataContext = new Classes.User();
    }

    private void BackBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainMainControl.Content = new MenuPage();
    }

    private void OkBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var user = UserSp.DataContext as Classes.User;

        if (user != null)
        {
            users.Add(user);
        }

        ExitFlag = true;
        MainMainControl.Content = new MenuPage();
    }
}