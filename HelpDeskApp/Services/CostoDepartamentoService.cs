using HelpDeskApp.DataAccess;
using HelpDeskApp.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace HelpDeskApp.Services
{
    internal class CostoDepartamentoService
    {
        public List<CostoMensualDepartamento> ObtenerCostosMensuales()
        {
            var lista = new List<CostoMensualDepartamento>();

            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT
                        d.Nombre AS Departamento,
                        c.Ano AS Año,
                        c.Mes,
                        ISNULL(c.NumeroTickets, 0) AS NumeroTicketsAtendidos,
                        ISNULL(c.CostoTotal, 0.00) AS CostoTotal
                    FROM Departamentos d
                    LEFT JOIN CostosDepartamento c ON d.DepartamentoID = c.DepartamentoID
                        AND c.Ano = YEAR(GETDATE())
                    ORDER BY d.Nombre ASC, c.Mes ASC;
                ";

                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new CostoMensualDepartamento
                        {
                            Departamento = reader.GetString(0),
                            Año = reader.GetInt32(1),
                            Mes = reader.GetInt32(2),
                            NumeroTicketsAtendidos = reader.GetInt32(3),
                            CostoTotal = reader.GetDecimal(4)
                        });
                    }
                }
            }

            return lista;
        }
    }
}

