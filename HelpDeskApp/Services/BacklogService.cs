using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HelpDeskApp.DataAccess;
using HelpDeskApp.Models;
using System.Data.SqlClient;


namespace HelpDeskApp.Services
{
    internal class BacklogService
    {
        public List<BacklogResumen> ObtenerResumenBacklog()
        {
            var lista = new List<BacklogResumen>();

            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT
                        p.Nombre AS Prioridad,
                        et.Nombre AS Estado,
                        COUNT(t.TicketID) AS NumeroDeTickets
                    FROM Tickets t
                    JOIN Prioridades p ON t.PrioridadID = p.PrioridadID
                    JOIN EstadosTicket et ON t.EstadoID = et.EstadoID
                    WHERE et.Nombre NOT IN ('Cerrado', 'Cancelado')
                    GROUP BY p.Nombre, et.Nombre, p.PrioridadID, et.Orden
                    ORDER BY p.PrioridadID ASC, et.Orden ASC;
                ";

                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new BacklogResumen
                        {
                            Prioridad = reader.GetString(0),
                            Estado = reader.GetString(1),
                            NumeroDeTickets = reader.GetInt32(2)
                        });
                    }
                }
            }

            return lista;
        }
    }
}
