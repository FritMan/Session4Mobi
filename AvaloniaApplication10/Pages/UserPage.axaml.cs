using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaApplication10.Classes;
using System.Linq;

namespace AvaloniaApplication10;

public partial class UserPage : UserControl
{
    public UserPage(User user)
    {
        InitializeComponent();
        try
        {
            UserSp.DataContext = user;
        }
        catch { }

        RedactBtn.Click += RedactBtn_Click;
        BackBtn.Click += BackBtn_Click;
        
    }

    private void BackBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Helper.MainMainControl.Content = new MenuPage();
    }

    private void RedactBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var red_user = UserSp.DataContext as User;

        var db_user = Helper.users.FirstOrDefault(el => el.Id == red_user.Id);

        if (db_user != null) 
        {
            db_user.Email = red_user.Email;
            db_user.Phone = red_user.Phone;
            db_user.Password = red_user.Password;
        }

        Helper.MainMainControl.Content = new MenuPage(); ;
    }
}