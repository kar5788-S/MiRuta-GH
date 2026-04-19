using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiRuta
{
    public partial class HomeScreen : Form
    {
        private void HomeScreen_Load(object sender, EventArgs e)
        {
            // Evaluamos el rol para ocultar controles
            switch (SesionActual.Rol)
            {
                case "ADMIN":
                    // Tiene acceso a todo, no ocultamos nada
                    break;

                case "CONDUCTOR":
                    // Ejemplo: Ocultar botón de gestionar unidades y rutas
                    btnUnidades.Visible = false;
                    btnRutas.Visible = false;
                    break;

                case "PASAJERO":
                    // Ocultar casi todo el menú lateral administrativo
                    btnConfi.Visible = false;
                    btnRutas.Visible = false;
                    btnUnidades.Visible = false;
                    btnUsuario.Visible = false;
                    break;

                case "CHECADOR":
                    // Ocultar módulo de usuarios
                    btnUsuario.Visible = false;
                    break;
            }
        }

        private Form formularioActivo = null;
        private Dictionary<Control, int> radiosControles = new Dictionary<Control, int>();

        public HomeScreen()
        {
            InitializeComponent();

            this.Load += HomeScreen_Load;

            AbrirFormularioHijo(new Inicio());

            RedondearControl(this, 30);
            RedondearControles(15, btnInicio, btnCerrar, btnConfi, btnRutas, btnMonitoreo, btnUnidades, btnUsuario);

        }
        private void RedondearControles(int radio, params Control[] controles)
        {
            foreach (Control ctrl in controles)
            {
                RedondearControl(ctrl, radio);
            }
        }

        private void RedondearControl(Control control, int radio)
        {
            // Usamos 'using' para liberar el GraphicsPath inmediatamente después de usarlo
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, radio, radio, 180, 90);
                path.AddArc(control.Width - radio, 0, radio, radio, 270, 90);
                path.AddArc(control.Width - radio, control.Height - radio, radio, radio, 0, 90);
                path.AddArc(0, control.Height - radio, radio, radio, 90, 90);
                path.CloseAllFigures();

                // Asignamos la región (la región sí se queda viva en el control)
                control.Region = new Region(path);
            }

            radiosControles[control] = radio;

            control.Paint -= SuavizarBordes_Paint;
            control.Paint += SuavizarBordes_Paint;
        }

        private void SuavizarBordes_Paint(object sender, PaintEventArgs e)
        {
            Control control = (Control)sender;
            int radio = radiosControles[control];

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Usamos 'using' aquí también, esto es CRÍTICO porque el evento Paint se ejecuta muchísimas veces
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, radio, radio, 180, 90);
                path.AddArc(control.Width - radio - 1, 0, radio, radio, 270, 90);
                path.AddArc(control.Width - radio - 1, control.Height - radio - 1, radio, radio, 0, 90);
                path.AddArc(0, control.Height - radio - 1, radio, radio, 90, 90);
                path.CloseAllFigures();

                Color colorFondo = control.Parent != null ? control.Parent.BackColor : this.BackColor;

                // El Pen ya lo tenías dentro de un using, lo cual es correcto
                using (Pen pen = new Pen(colorFondo, 2f))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        private void AbrirFormularioHijo(Form formularioHijo)
        {
            if (formularioActivo != null)
            {
                formularioActivo.Close();
            }

            formularioActivo = formularioHijo;

            formularioHijo.TopLevel = false;

            formularioHijo.FormBorderStyle = FormBorderStyle.None;
            formularioHijo.Dock = DockStyle.Fill;

            panelCont.Controls.Add(formularioHijo);
            panelCont.Tag = formularioHijo;
            formularioHijo.BringToFront();
            formularioHijo.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Personal());
        }

        private void btnUnidades_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Unidades());
        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Inicio());
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblMin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panelContenedor_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRutas_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new Rutas());
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Estás seguro de que deseas cerrar sesión?", "Cerrar Sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                // 2. Limpiamos los datos de la clase estática (¡Muy importante!)
                SesionActual.IdUsuario = 0;
                SesionActual.Username = null;
                SesionActual.Rol = null;

                // 3. Reiniciamos la aplicación para volver al Login limpiamente
                // Esto cierra todas las ventanas abiertas, limpia la memoria y arranca desde cero.
                Application.Restart();
            }
        }
    }
}
