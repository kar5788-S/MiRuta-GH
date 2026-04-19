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
    public partial class addUnidades : Form
    {
        public addUnidades()
        {
            InitializeComponent();
        }

        private void addUnidades_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtCapacidad.Text) ||
                string.IsNullOrWhiteSpace(txtEstatus.Text) ||
                string.IsNullOrWhiteSpace(txtIdRuta.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Usar Try-Catch para capturar errores de SQL (como placas duplicadas o IDs de ruta que no existen)
            try
            {
                // Instanciamos TU clase de conexión
                ConexionBD bd = new ConexionBD();
                SqlConnection conexion = bd.abrir();

                if (conexion != null)
                {
                    // 3. Crear el Query con parámetros para evitar SQL Injection
                    string query = "INSERT INTO Unidad (placa, modelo, capacidad, estatus, id_ruta) " +
                                   "VALUES (@placa, @modelo, @capacidad, @estatus, @id_ruta)";

                    SqlCommand comando = new SqlCommand(query, conexion);

                    // 4. Agregar los valores desde los TextBox
                    comando.Parameters.AddWithValue("@placa", txtPlaca.Text);
                    comando.Parameters.AddWithValue("@modelo", txtModel.Text);
                    comando.Parameters.AddWithValue("@capacidad", int.Parse(txtCapacidad.Text)); // Se convierte a entero
                    comando.Parameters.AddWithValue("@estatus", txtEstatus.Text);
                    comando.Parameters.AddWithValue("@id_ruta", int.Parse(txtIdRuta.Text)); // Se convierte a entero

                    // 5. Ejecutar la instrucción
                    int resultado = comando.ExecuteNonQuery();

                    if (resultado > 0)
                    {
                        MessageBox.Show("Unidad agregada con éxito", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Cerramos la conexión y la ventana actual
                        bd.cerrar();
                        this.Close();
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Capacidad e ID de Ruta deben ser valores numéricos", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (SqlException ex)
            {
                // Esto atrapa errores de llaves foráneas o restricciones CHECK de tu SQL
                MessageBox.Show("Error de base de datos: " + ex.Message, "Error SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message);
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCapacidad_TextChanged(object sender, EventArgs e)
        {

        }

        private void ckbInactiva_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
