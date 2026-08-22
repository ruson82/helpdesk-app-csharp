using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDeskApp.Models
{
    public class TecnicoRanking
    {
        public int EmpleadoID { get; set; }
        public string NombreCompleto { get; set; }
        public int NumeroTicketsCerrados { get; set; }
        public double HorasPromedioResolucion { get; set; }
    }
}
