using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISiEscuela.Domain.Entities
{

    public enum UserRole { Alumno: 1, Profesor = 2, Admin = 3 }

    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public UserRole Role { get; set; }

    }
}
