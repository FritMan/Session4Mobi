using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaApplication10.Classes;
using System.IO;
using System.Linq;
using static AvaloniaApplication10.Classes.Helper;

namespace AvaloniaApplication10;

public partial class AuthPage : UserControl
{
    public AuthPage()
    {
        InitializeComponent();
        OkBtn.Click += OkBtn_Click;
    }

    private void OkBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var user = users.FirstOrDefault(el => el.Password == PassTb.Text && el.Login == LogTb.Text);

        if (user != null)
        {
            MainMainControl.Content = new UserPage(user);

            if (!File.Exists(AppData + "/authuser.csv"))
            {
                string LoginAndPssword = $"{user.Login};{user.Password}";

                File.WriteAllText(AppData + "/authuser.csv", LoginAndPssword);
            }
        }
    }

    private void AuthLoad()
    {

        if (File.Exists(AppData + "/authuser.csv"))
        {
            string UserAndLogin = File.ReadAllText(AppData + "/authuser.csv");
            var res = UserAndLogin.Split(";");

            var user = Helper.users.FirstOrDefault(el => el.Password == res[1] && el.Login == res[0]);

            if (user != null)
            {
                MainMainControl.Content = new UserPage(user);
            }
            else
            {
                return;
            }
        }
    }

    private void StackPanel_Loaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if(ExitFlag == false)
        {
            AuthLoad();
        }
        else
        {
            File.Delete(AppData + "/authuser.csv");
            ExitFlag = false;
        }
        
    }
}