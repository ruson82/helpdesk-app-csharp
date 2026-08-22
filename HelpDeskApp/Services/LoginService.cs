using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HelpDeskApp.Models;
using HelpDeskApp.DataAccess;
using System.Data.SqlClient;

namespace HelpDeskApp.Services
{
    internal class LoginService
    {
        public EmpleadoLogin ValidarCredenciales(string usuario, string clave)
        {
            using (var conn = DbConnectionHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT EmpleadoID, Nombre + ' ' + Apellidos AS NombreCompleto, EsTecnico, DepartamentoID
                    FROM Empleados
                    WHERE Login = @usuario AND Clave = @clave";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@usuario", usuario);
                    cmd.Parameters.AddWithValue("@clave", clave);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new EmpleadoLogin
                            {
                                EmpleadoID = reader.GetInt32(0),
                                NombreCompleto = reader.GetString(1),
                                EsTecnico = reader.GetBoolean(2),
                                DepartamentoID=reader.GetInt32(3)
                            };
                        }
                    }
                }
            }

            return null; // Login inválido
        }
    }
}
