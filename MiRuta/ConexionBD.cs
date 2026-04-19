using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiRuta
{
    internal class ConexionBD
    {
        SqlConnection conexion = new SqlConnection(@"Data Source = KAROLSALVA57\SQLEXPRESS; Initial Catalog = MiRutaDB; Integrated Security = True");

        public SqlConnection abrir()
        {
            try
            {
                if (conexion.State == ConnectionState.Closed)
                    conexion.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir la base de datos: " + ex.Message);
            }
            return conexion;
        }
        public void cerrar()
        {
            if (conexion.State == ConnectionState.Open)
                conexion.Close();
        }
    }
}
