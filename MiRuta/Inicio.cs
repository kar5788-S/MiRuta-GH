using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiRuta
{
    public partial class Inicio : Form
    {
        // Diccionario para guardar el radio de cada control y usarlo al pintarlo
        private Dictionary<Control, int> radiosControles = new Dictionary<Control, int>();

        public Inicio()
        {
            InitializeComponent();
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

        private void Inicio_Load(object sender, EventArgs e)
        {
            CargarEstadisticas();
            CargarTablaUnidades();

            RedondearControl(this, 30);
            RedondearControl(pnlAct, 15);
            RedondearControl(pnlMan, 15);
            RedondearControl(pnlTur, 15);
            RedondearControl(btnAdd, 15);
            RedondearControl(btnVer, 15);
            RedondearControl(btnMoniter, 15);
        }

        private void CargarEstadisticas()
        {
            try
            {
                ConexionBD bd = new ConexionBD();
                SqlConnection conexion = bd.abrir();

                if (conexion != null)
                {
                    string query = @"
                        SELECT 
                            (SELECT COUNT(*) FROM Unidad) AS TotalUnidades,
                            (SELECT COUNT(*) FROM Unidad WHERE estatus = 'Activa') AS UnidadesActivas,
                            (SELECT COUNT(*) FROM Unidad WHERE estatus = 'Mantenimiento') AS UnidadesMantenimiento,
                            (SELECT COUNT(*) FROM Empleado) AS TotalChoferes,
                            (SELECT COUNT(*) FROM Empleado WHERE estatus = 'Activo') AS ChoferesActivos
                    ";

                    SqlCommand comando = new SqlCommand(query, conexion);
                    SqlDataReader reader = comando.ExecuteReader();

                    if (reader.Read())
                    {
                        int totalUnidades = Convert.ToInt32(reader["TotalUnidades"]);
                        int unidadesActivas = Convert.ToInt32(reader["UnidadesActivas"]);
                        int unidadesMantenimiento = Convert.ToInt32(reader["UnidadesMantenimiento"]);
                        int totalChoferes = Convert.ToInt32(reader["TotalChoferes"]);
                        int choferesActivos = Convert.ToInt32(reader["ChoferesActivos"]);

                        lblAct.Text = $"{unidadesActivas} / {totalUnidades}";
                        lblMan.Text = $"{unidadesMantenimiento} / {totalUnidades}";
                        lblTur.Text = $"{choferesActivos} / {totalChoferes}";
                    }
                    bd.cerrar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las estadísticas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarTablaUnidades()
        {
            try
            {
                ConexionBD bd = new ConexionBD();
                SqlConnection conexion = bd.abrir();

                if (conexion != null)
                {
                    string query = "SELECT * FROM Unidad";

                    SqlCommand comando = new SqlCommand(query, conexion);
                    SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    dgvInicio.DataSource = tabla;
                    bd.cerrar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la tabla de unidades: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void dgvInicio_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void btnMoniter_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }
    }
}