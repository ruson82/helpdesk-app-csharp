using HelpDeskApp.DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDeskApp.Services
{
    internal class SeguimientoService
    {
        public DataTable ObtenerMisTickets(int empleadoId, bool esTecnico)
        {
            var dt = new DataTable();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                string query = esTecnico ?
                    @"SELECT t.TicketID, t.Titulo, e.Nombre AS Estado 
                      FROM Tickets t 
                      JOIN EstadosTicket e ON t.EstadoID = e.EstadoID
                      WHERE TecnicoAsignadoID = @id" :

                    @"SELECT t.TicketID, t.Titulo, e.Nombre AS Estado 
                      FROM Tickets t
                      JOIN EstadosTicket e ON t.EstadoID = e.EstadoID
                      WHERE EmpleadoSolicitanteID = @id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", empleadoId);
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        public DataTable ObtenerEstados()
        {
            var dt = new DataTable();
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT EstadoID, Nombre FROM EstadosTicket";

                using (var cmd = new SqlCommand(query, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public void ActualizarEstadoConSeguimiento(int ticketId, int estadoNuevo, string comentario, int tiempo, bool privado, int empleadoId)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                // Obtener el estado actual del ticket
                int estadoAnterior = 0;
                using (var cmdGet = new SqlCommand("SELECT EstadoID FROM Tickets WHERE TicketID = @ticketId", conn))
                {
                    cmdGet.Parameters.AddWithValue("@ticketId", ticketId);
                    estadoAnterior = (int)cmdGet.ExecuteScalar();
                }

                // Insertar seguimiento
                string seguimientoSQL = @"
                INSERT INTO SeguimientoTickets 
                (TicketID, EmpleadoID, Comentario, FechaRegistro, EstadoAnteriorID, EstadoNuevoID, TiempoInvertidoMinutos, Privado)
                VALUES 
                (@ticketId, @empleadoId, @comentario, GETDATE(), @estadoAnterior, @estadoNuevo, @tiempo, @privado);";

                using (var cmdSeg = new SqlCommand(seguimientoSQL, conn))
                {
                    cmdSeg.Parameters.AddWithValue("@ticketId", ticketId);
                    cmdSeg.Parameters.AddWithValue("@empleadoId", empleadoId);
                    cmdSeg.Parameters.AddWithValue("@comentario", comentario);
                    cmdSeg.Parameters.AddWithValue("@estadoAnterior", estadoAnterior);
                    cmdSeg.Parameters.AddWithValue("@estadoNuevo", estadoNuevo);
                    cmdSeg.Parameters.AddWithValue("@tiempo", tiempo);
                    cmdSeg.Parameters.AddWithValue("@privado", privado ? 1 : 0);
                    cmdSeg.ExecuteNonQuery();
                }

                // Actualizar el estado en la tabla Tickets
                string updateTicketSQL = @"
                UPDATE Tickets
                SET EstadoID = @estadoNuevo,
                FechaActualizacion = GETDATE()" +
                        (estadoNuevo == 5 || estadoNuevo == 6 ? ", FechaCierre = GETDATE()" : "") + @"
                WHERE TicketID = @ticketId;";

                using (var cmdUpd = new SqlCommand(updateTicketSQL, conn))
                {
                    cmdUpd.Parameters.AddWithValue("@estadoNuevo", estadoNuevo);
                    cmdUpd.Parameters.AddWithValue("@ticketId", ticketId);
                    cmdUpd.ExecuteNonQuery();
                }
            }
        }

    }
}
