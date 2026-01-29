using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication10.Classes
{
    public static class Helper
    {
        public static User AuthUser = new User();

        public static bool AuthUserFlag = false;

        public static bool ExitFlag = false;

        public static ContentControl MainMainControl = new ContentControl();

        public static List<User> users = new List<User>
        {
            new User {Login="1", Password="1", Name="Михаил", Surname="Ломов", Patronimic="Иванович", DateBirth="17.01.2000", Email="mish@mail.ru", Phone="+7 (523) 542 54 21"},
            new User {Login="2", Password="2", Name="Сергей", Surname="Ломов", Patronimic="Иванович", DateBirth="18.02.2001", Email="serg@mail.ru", Phone="+7 (364) 756 54 21"}
        };

        public static string AppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
    }
}
