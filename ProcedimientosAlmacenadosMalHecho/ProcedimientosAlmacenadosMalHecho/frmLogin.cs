using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProcedimientosAlmacenadosMalHecho
{
    public partial class frmLogin : Form
    {
        AccesoBD objDatos;
        public frmLogin()
        {
            InitializeComponent();
            objDatos = new AccesoBD();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(tbName.Text) && !string.IsNullOrWhiteSpace(tbPass.Text))
                {
                    if(objDatos.autenticarUsuario(tbName.Text, tbPass.Text))
                    {
                        MessageBox.Show("Bienvenido " + tbName.Text, "Mensaje de la puta cabra", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //Cerrar formulario actual y abrir el otro, vale
                        frmPrincipal principal = new frmPrincipal();
                        principal.Show();
                        this.Hide();

                    }
                    else
                    {
                        MessageBox.Show("Usuario no encontrado. Verifique sus credenciales", "Mensaje de la puta cabra", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }
                else
                {
                    MessageBox.Show("Estás pendejo, esta vacio algo", "Mensaje de la puta cabra", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Mensaje de la puta cabra", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
    }
}
