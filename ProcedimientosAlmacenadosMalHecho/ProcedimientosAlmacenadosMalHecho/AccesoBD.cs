using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using System.Data.SqlClient;

namespace ProcedimientosAlmacenadosMalHecho
{
    class AccesoBD
    {
        string connectionString = "Data Source =localhost\\SQLEXPRESS; Initial Catalog=project_manager; Integrated Security=True";
        SqlConnection conn;
        SqlDataReader reader;

        public bool autenticarUsuario(string _name, string _password)
        {
            bool bandera = false;
            using (conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand command = new SqlCommand("spAutenticarUsuario", conn);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@nombre", _name);
                    command.Parameters.AddWithValue("@contrasena", _password);

                    conn.Open();
                    reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        int autenticado = int.Parse(reader["Autenticado"].ToString());
                        if (autenticado == 1)
                        {
                            bandera = true;
                        }
                        else
                        {
                            bandera = false;
                        }
                    }
                    conn.Close();
                }
                catch (Exception)
                {
                    throw;
                }
                finally
                {
                    conn.Close();
                }
            }
            return bandera;
        }
    }
}
