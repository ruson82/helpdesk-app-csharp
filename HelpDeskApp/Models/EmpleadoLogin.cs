using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDeskApp.Models
{
    internal class EmpleadoLogin
    {
        public int EmpleadoID { get; set; }
        public string NombreCompleto { get; set; }
        public bool EsTecnico { get; set; }
        public int DepartamentoID { get; set; }
    }
}
