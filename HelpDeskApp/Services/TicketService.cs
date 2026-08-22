
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using HelpDeskApp.DataAccess;

namespace HelpDeskApp.Services
{
    internal class TicketService
    {
        public void CrearNuevoTicket(int depId, int servId, int prioridadId, string titulo, string descripcion, int solicitanteId)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                // 1. Obtener el siguiente TicketID estimado
                int nuevoId = 1;
                using (var cmdId = new SqlCommand("SELECT ISNULL(MAX(TicketID), 0) + 1 FROM Tickets", conn))
                {
                    nuevoId = (int)cmdId.ExecuteScalar();
                }

                // 2. Generar el número de ticket
                string numeroTicket = $"TK-{DateTime.Now:yyyyMM}-{nuevoId.ToString("D4")}";

                // 3. Insertar el ticket
                string query = @"
                    INSERT INTO Tickets 
                    (NumeroTicket, Titulo, Descripcion, DepartamentoSolicitanteID, ServicioID, PrioridadID, EstadoID, EmpleadoSolicitanteID, FechaCreacion)
                    VALUES 
                    (@numero, @titulo, @desc, @dep, @serv, @prio,
                     (SELECT EstadoID FROM EstadosTicket WHERE Nombre = 'Nuevo'),
                     @solicitante, GETDATE())";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@numero", numeroTicket);
                    cmd.Parameters.AddWithValue("@titulo", titulo);
                    cmd.Parameters.AddWithValue("@desc", descripcion);
                    cmd.Parameters.AddWithValue("@dep", depId);
                    cmd.Parameters.AddWithValue("@serv", servId);
                    cmd.Parameters.AddWithValue("@prio", prioridadId);
                    cmd.Parameters.AddWithValue("@solicitante", solicitanteId);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
