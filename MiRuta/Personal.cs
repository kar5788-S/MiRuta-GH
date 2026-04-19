using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiRuta
{
    public partial class Personal : Form
    {
        public Personal()
        {
            InitializeComponent();
        }

        // --- MÉTODO PARA MOSTRAR LOS EMPLEADOS CON SUS NOMBRES DE RUTA ---
        private void MostrarPersonal(string filtro = "")
        {
            try
            {
                ConexionBD bd = new ConexionBD();
                SqlConnection conexion = bd.abrir();

                if (conexion != null)
                {
                    // Usamos INNER JOIN para traer el nombre de la ruta y el nombre del usuario
                    string query = @"SELECT E.id_empleado AS ID, 
                                            E.nombre AS Nombre, 
                                            E.telefono AS Telefono, 
                                            E.fecha_contratacion AS [Fecha Contratación], 
                                            E.estatus AS Estatus, 
                                            R.nombre_ruta AS Ruta,
                                            U.username AS Usuario
                                     FROM Empleado E
                                     INNER JOIN Ruta R ON E.id_ruta = R.id_ruta
                                     INNER JOIN Usuario U ON E.id_usuario = U.id_usuario";

                    // Si hay filtro (búsqueda)
                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        query += " WHERE E.nombre LIKE @filtro OR R.nombre_ruta LIKE @filtro";
                    }

                    SqlCommand comando = new SqlCommand(query, conexion);
                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        comando.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                    }

                    SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                    DataTable tablaPersonal = new DataTable();
                    adaptador.Fill(tablaPersonal);

                    // Asignamos al DataGridView
                    dgvPersonal.DataSource = tablaPersonal;

                    bd.cerrar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar personal: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Personal_Load(object sender, EventArgs e)
        {
            // Cargamos los datos apenas abra la ventana
            MostrarPersonal();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Botón Agregar
            agregar vtnAgregar = new agregar();
            vtnAgregar.ShowDialog();
            MostrarPersonal(); // Refrescar al cerrar
        }

        private void btnactu_Click(object sender, EventArgs e)
        {
            // Botón Actualizar
            updPersonal upd = new updPersonal();
            upd.ShowDialog();
            MostrarPersonal(); // Refrescar al cerrar
        }

        private void btnempleado_Click(object sender, EventArgs e)
        {
            MostrarPersonal();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}