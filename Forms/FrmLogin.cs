using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TechPCStore.DAO;
using TechPCStore.Utils;

namespace TechPCStore.Forms
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Ingrese un usuario", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Ingrese una contraseña", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            UsuarioDAO dao = new UsuarioDAO();
            var usuario = dao.ValidarLogin(txtUsuario.Text, txtPassword.Text);

            if (usuario != null)
            {
                SesionActual.UsuarioActual = usuario;
                dao.ActualizarUltimoAcceso(usuario.IdUsuario);

                MessageBox.Show($"Bienvenido, {usuario.NombreCompleto}", "Acceso Exitoso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                 FrmMenuPrincipal menu = new FrmMenuPrincipal();
                 menu.Show();
                 this.Hide();
                MessageBox.Show("Login exitoso! El menú principal aún no está creado.", "Info");
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Error de Acceso",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}