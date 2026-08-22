using HelpDeskApp.Models;
using HelpDeskApp.DataAccess;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace HelpDeskApp.Services
{
    public class RankingService
    {
        public List<TecnicoRanking> ObtenerTopTecnicos()
        {
            var lista = new List<TecnicoRanking>();

            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT TOP 5 
                        e.EmpleadoID,
                        e.Nombre + ' ' + e.Apellidos AS NombreCompletoTecnico,
                        COUNT(t.TicketID) AS NumeroTicketsCerrados,
                        AVG(DATEDIFF(HOUR, t.FechaAsignacion, t.FechaCierre)) AS HorasPromedioResolucion
                    FROM Tickets t
                    JOIN Empleados e ON t.TecnicoAsignadoID = e.EmpleadoID
                    WHERE t.FechaCierre IS NOT NULL 
                        AND t.FechaAsignacion IS NOT NULL 
                        AND t.FechaCierre >= DATEADD(DAY, -180, GETDATE()) 
                    GROUP BY e.EmpleadoID, e.Nombre, e.Apellidos
                    ORDER BY AVG(DATEDIFF(HOUR, t.FechaAsignacion, t.FechaCierre)) ASC;";

                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new TecnicoRanking
                        {
                            EmpleadoID = reader.GetInt32(0),
                            NombreCompleto = reader.GetString(1),
                            NumeroTicketsCerrados = reader.GetInt32(2),
                            HorasPromedioResolucion = Convert.ToDouble(reader.GetValue(3))
                        });
                    }
                }
            }

            return lista;
        }
    }
}
