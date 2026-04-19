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
    public partial class updateUnidades : Form
    {
        public updateUnidades()
        {
            InitializeComponent();
        }

        private void updateUnidades_Load(object sender, EventArgs e)
        {

        }

        private void btnBucarID_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdUnidad.Text))
            {
                MessageBox.Show("Ingresa un ID para buscar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                ConexionBD bd = new ConexionBD();
                SqlConnection conexion = bd.abrir();

                if (conexion != null)
                {
                    string query = "SELECT * FROM Unidad WHERE id_unidad = @id";
                    SqlCommand comando = new SqlCommand(query, conexion);
                    comando.Parameters.AddWithValue("@id", txtIdUnidad.Text);

                    SqlDataReader leer = comando.ExecuteReader();

                    if (leer.Read()) // Si encuentra el registro
                    {
                        // Llenamos los TextBox con lo que hay en la BD
                        txtPlaca.Text = leer["placa"].ToString();
                        txtModel.Text = leer["modelo"].ToString();
                        txtCapacidad.Text = leer["capacidad"].ToString();
                        // txtEstatus.Text = leer["estatus"].ToString();
                        txtIdRuta.Text = leer["id_ruta"].ToString();

                        MessageBox.Show("Unidad encontrada. Ahora puedes editar los campos.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No existe ninguna unidad con ese ID.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    bd.cerrar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdUnidad.Text)) return;

            try
            {
                ConexionBD bd = new ConexionBD();
                SqlConnection conexion = bd.abrir();

                if (conexion != null)
                {
                    // Consulta UPDATE
                    string query = @"UPDATE Unidad 
                                   SET placa = @placa, modelo = @modelo, capacidad = @capacidad, 
                                       estatus = @estatus, id_ruta = @id_ruta 
                                   WHERE id_unidad = @id";

                    SqlCommand comando = new SqlCommand(query, conexion);

                    // Parámetros
                    comando.Parameters.AddWithValue("@id", txtIdUnidad.Text);
                    comando.Parameters.AddWithValue("@placa", txtPlaca.Text);
                    comando.Parameters.AddWithValue("@modelo", txtModel.Text);
                    comando.Parameters.AddWithValue("@capacidad", int.Parse(txtCapacidad.Text));
                    
                    comando.Parameters.AddWithValue("@id_ruta", int.Parse(txtIdRuta.Text));

                    int filas = comando.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Unidad actualizada correctamente.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        bd.cerrar();
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
