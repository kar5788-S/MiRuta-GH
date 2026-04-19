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
    public partial class Rutas : Form
    {
        public Rutas()
        {
            InitializeComponent();
        }

        private void Rutas_Load(object sender, EventArgs e)
        {
            MostrarRutas();
        }

        // --- MÉTODO PARA CARGAR DATOS CON INNER JOIN ---
        private void MostrarRutas(string filtro = "")
        {
            try
            {
                ConexionBD bd = new ConexionBD();
                SqlConnection conexion = bd.abrir();

                if (conexion != null)
                {
                    // Traemos el nombre del dueño uniendo la tabla Ruta con DuenoRuta
                    string query = @"SELECT R.id_ruta AS ID, 
                                            R.nombre_ruta AS [Nombre de Ruta], 
                                            R.descripcion AS Descripción, 
                                            R.zona AS Zona, 
                                            D.nombre AS Dueño
                                     FROM Ruta R
                                     INNER JOIN DuenoRuta D ON R.id_dueno = D.id_dueno";

                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        query += " WHERE R.nombre_ruta LIKE @filtro OR R.zona LIKE @filtro";
                    }

                    SqlCommand comando = new SqlCommand(query, conexion);
                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        comando.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                    }

                    SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                    DataTable tablaRutas = new DataTable();
                    adaptador.Fill(tablaRutas);

                    dgvRutas.DataSource = tablaRutas;

                    bd.cerrar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar rutas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            //addRutas vtnAgregar = new addRutas();
            //vtnAgregar.ShowDialog();
            MostrarRutas(); // Refresca la tabla al cerrar
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //updRutas vtnActualizar = new updRutas();
            //vtnActualizar.ShowDialog();
            MostrarRutas(); // Refresca la tabla al cerrar
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Asumiendo que tu cuadro de búsqueda se llama txtSearchRuta
            // MostrarRutas(txtSearchRuta.Text);
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            // Botón para refrescar y ver todo
            MostrarRutas();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Reutiliza la lógica de eliminar que usamos en Unidades
            // Validando contra txtDeleteRuta o como se llame tu TextBox de ID
            if (string.IsNullOrWhiteSpace(txtDelete.Text))
            {
                MessageBox.Show("Ingresa el ID de la ruta a eliminar");
                return;
            }

            DialogResult confirm = MessageBox.Show("¿Eliminar esta ruta?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    ConexionBD bd = new ConexionBD();
                    SqlConnection conexion = bd.abrir();
                    string query = "DELETE FROM Ruta WHERE id_ruta = @id";
                    SqlCommand cmd = new SqlCommand(query, conexion);
                    cmd.Parameters.AddWithValue("@id", txtDelete.Text);
                    cmd.ExecuteNonQuery();
                    bd.cerrar();
                    MostrarRutas();
                    MessageBox.Show("Ruta eliminada");
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }
    }
}