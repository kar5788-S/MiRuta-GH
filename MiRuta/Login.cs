using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MiRuta
{
    public partial class Login : Form
    {
        private Dictionary<Control, int> radiosControles = new Dictionary<Control, int>();

        public Login()
        {
            InitializeComponent();
            RedondearControl(btnAcceder, 15);
        }

        private void RedondearControl(Control control, int radio)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radio, radio, 180, 90);
            path.AddArc(control.Width - radio, 0, radio, radio, 270, 90);
            path.AddArc(control.Width - radio, control.Height - radio, radio, radio, 0, 90);
            path.AddArc(0, control.Height - radio, radio, radio, 90, 90);
            path.CloseAllFigures();

            control.Region = new Region(path);

            radiosControles[control] = radio;

            control.Paint -= SuavizarBordes_Paint;
            control.Paint += SuavizarBordes_Paint;
        }

        private void SuavizarBordes_Paint(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;
            int radio = radiosControles[control];
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radio, radio, 180, 90);
            path.AddArc(control.Width - radio - 1, 0, radio, radio, 270, 90);
            path.AddArc(control.Width - radio - 1, control.Height - radio - 1, radio, radio, 0, 90);
            path.AddArc(0, control.Height - radio - 1, radio, radio, 90, 90);
            path.CloseAllFigures();

            Color colorFondo = control.Parent != null ? control.Parent.BackColor : this.BackColor;

            using (Pen pen = new Pen(colorFondo, 2f))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        // ==========================================
        // BOTÓN DE ACCEDER MODIFICADO CON ConexionBD
        // ==========================================
        private void btnAcceder_Click(object sender, EventArgs e)
        {
            // 1. Validar que las cajas no estén vacías
            if (string.IsNullOrWhiteSpace(txtUserLogin.Text) || string.IsNullOrWhiteSpace(txtContraLogin.Text))
            {
                MessageBox.Show("Por favor, ingresa tu usuario y contraseña.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. La consulta SQL cruzando Usuario y Rol
            string query = @"
                SELECT U.id_usuario, U.username, R.nombre_rol 
                FROM Usuario U
                INNER JOIN Rol R ON U.id_rol = R.id_rol
                WHERE U.username = @user AND U.password_hash = @pass AND U.activo = 1";

            // 3. Instanciamos tu clase de conexión
            ConexionBD db = new ConexionBD();
            SqlConnection conexion = db.abrir();

            // 4. Verificamos que la conexión se haya abierto correctamente
            if (conexion != null && conexion.State == ConnectionState.Open)
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    // Parámetros para evitar inyección SQL
                    comando.Parameters.AddWithValue("@user", txtUserLogin.Text);
                    comando.Parameters.AddWithValue("@pass", txtContraLogin.Text);

                    try
                    {
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read()) // Si encuentra un usuario que coincida
                            {
                                // 5. Guardamos los datos en nuestra clase estática de sesión
                                SesionActual.IdUsuario = Convert.ToInt32(reader["id_usuario"]);
                                SesionActual.Username = reader["username"].ToString();
                                SesionActual.Rol = reader["nombre_rol"].ToString();

                                // 6. Abrimos la pantalla principal y ocultamos el login
                                HomeScreen ventanaPrincipal = new HomeScreen();
                                ventanaPrincipal.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Usuario o contraseña incorrectos, o cuenta inactiva.", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al consultar la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        // 7. SIEMPRE cerramos la conexión al terminar
                        db.cerrar();
                    }
                }
            }
        }

        private void txtContraLogin_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtUserLogin_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblOlvideContra_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }
    }
}