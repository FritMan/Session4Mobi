using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication10.Classes
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Surname { get; set; }

        public string Patronimic { get; set; }
        public string Email { get; set; }

        public string Phone { get; set; }
        public string Password { get; set; }

        public string Login { get; set; }

        public string DateBirth { get; set; }

        public string? Age
        {
            get
            {
                var delta = (DateTime.Now.Date - DateTime.Parse(DateBirth).Date).Days;
                var age = delta / 365;
                return $"{age}";
            }
        }

        public string? Fio
        {
            get
            {
                return $"{Surname} {Name[0]};{Patronimic[0]}";
            }
        }
    }
}
