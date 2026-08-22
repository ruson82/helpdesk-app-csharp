using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDeskApp.Models
{
    internal class BacklogResumen
    {
        public string Prioridad { get; set; }
        public string Estado { get; set; }
        public int NumeroDeTickets { get; set; }
    }
}
