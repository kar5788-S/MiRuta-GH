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
    public partial class Unidades : Form
    {
        public Unidades()
        {
            InitializeComponent();
        }

        private void Unidades_Load(object sender, EventArgs e)
        {
            MostrarDatos();
        }

        private void MostrarDatos(string filtro = "")
        {
            try
            {
                ConexionBD bd = new ConexionBD();
                SqlConnection conexion = bd.abrir();

                if (conexion != null)
                {
                    // Consulta base
                    string query = "SELECT * FROM Unidad";

                    // Si enviamos una letra o palabra para buscar, modificamos la consulta
                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        query += " WHERE placa LIKE @filtro OR modelo LIKE @filtro OR estatus LIKE @filtro";
                    }

                    SqlCommand comando = new SqlCommand(query, conexion);

                    if (!string.IsNullOrWhiteSpace(filtro))
                    {
                        comando.Parameters.AddWithValue("@filtro", "%" + filtro + "%");
                    }

                    // Usamos un adaptador para llenar el DataGridView fácilmente
                    SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                    DataTable tablaUnidades = new DataTable();
                    adaptador.Fill(tablaUnidades);


                    dgvUnidades.DataSource = tablaUnidades;

                    bd.cerrar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            addUnidades vtnAgregar = new addUnidades();
            vtnAgregar.ShowDialog();
            MostrarDatos();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDelete.Text))
            {
                MessageBox.Show("Por favor, ingresa el ID de la unidad que deseas eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Pedir confirmación al usuario (buena práctica para evitar borrar por error)
            DialogResult confirmacion = MessageBox.Show("¿Estás seguro de que deseas eliminar permanentemente esta unidad?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    // 3. Usar TU clase de conexión
                    ConexionBD bd = new ConexionBD();
                    SqlConnection conexion = bd.abrir();

                    if (conexion != null)
                    {
                        // 4. Definir la consulta SQL
                        string query = "DELETE FROM Unidad WHERE id_unidad = @id";
                        SqlCommand comando = new SqlCommand(query, conexion);

                        // Asignamos el ID desde la caja de texto txtDelete
                        comando.Parameters.AddWithValue("@id", txtDelete.Text);

                        // 5. Ejecutar la instrucción
                        int filasAfectadas = comando.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            MessageBox.Show("Unidad eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 6. Limpiar la caja de texto y refrescar la tabla automáticamente
                            txtDelete.Clear();
                            MostrarDatos();
                        }
                        else
                        {
                            MessageBox.Show("No se encontró ninguna unidad con el ID proporcionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        // 7. Cerramos la conexión
                        bd.cerrar();
                    }
                }
                catch (SqlException ex)
                {
                    // Este error ocurre si intentas borrar una unidad que ya tiene registros en otras tablas (Ubicación, Jornada, etc.)
                    MessageBox.Show("No se puede eliminar la unidad porque tiene registros relacionados en el sistema.", "Error de Integridad", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            updateUnidades vtnActualizar = new updateUnidades();
            vtnActualizar.ShowDialog();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            MostrarDatos();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            MostrarDatos(txtSearch.Text);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
