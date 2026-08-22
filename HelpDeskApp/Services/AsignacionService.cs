using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using HelpDeskApp.DataAccess;

namespace HelpDeskApp.Services
{
    internal class AsignacionService
    {
        public DataTable ObtenerTicketsNoAsignados()
        {
            var dt = new DataTable();

            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT t.TicketID, t.Titulo, t.FechaCreacion, d.Nombre AS Departamento
                    FROM Tickets t
                    JOIN Departamentos d ON t.DepartamentoSolicitanteID = d.DepartamentoID
                    WHERE t.TecnicoAsignadoID IS NULL
                    AND t.EstadoID = (SELECT EstadoID FROM EstadosTicket WHERE Nombre = 'Nuevo')";

                using (var cmd = new SqlCommand(query, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public DataTable ObtenerTecnicos()
        {
            var dt = new DataTable();

            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT EmpleadoID, Nombre + ' ' + Apellidos AS NombreCompleto
                    FROM Empleados
                    WHERE EsTecnico = 1 AND DepartamentoID IS NOT NULL";

                using (var cmd = new SqlCommand(query, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public void AsignarTecnico(int ticketId, int tecnicoId, int asignadorId)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    UPDATE Tickets
                    SET TecnicoAsignadoID = @tecnico,
                        ResponsableAsignacionID = @asignador,
                        FechaAsignacion = GETDATE(),
                        EstadoID = (SELECT EstadoID FROM EstadosTicket WHERE Nombre = 'Asignado')
                    WHERE TicketID = @ticket";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@tecnico", tecnicoId);
                    cmd.Parameters.AddWithValue("@asignador", asignadorId);
                    cmd.Parameters.AddWithValue("@ticket", ticketId);

                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
