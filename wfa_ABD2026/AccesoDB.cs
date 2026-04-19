using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.


namespace wfa_ABD2026
{
    public class AccesoDB
    {
        string connectionString = "Data Source=LESS\\SQLEXPRESS; " +
            "Initial Catalog=dbTallerMecanico; " +
            "Encrypt=False; " +
            "Integrated Security=True;" +
            "TrustServerCertificate=True";
        SqlConnection conection;
        public AccesoDB()
        {
            conection = new SqlConnection(connectionString);
        }
        public Boolean autenticarUsuario (string usuario, string pass)
        {
            
        }
    }
}
