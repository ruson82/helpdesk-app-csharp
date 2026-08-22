using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDeskApp.Models
{
    internal class CostoMensualDepartamento
    {
        public string Departamento { get; set; }
        public int Año { get; set; }
        public int Mes { get; set; }
        public int NumeroTicketsAtendidos { get; set; }
        public decimal CostoTotal { get; set; }
    }
}
