using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISiEscuela.Domain.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Ciclo { get; set; }
        public int? ProfesorId { get; set; }
    }
}
