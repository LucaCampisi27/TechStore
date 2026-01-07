using System;
using System.Drawing;
using System.Windows.Forms;
using TechPCStore.Utils;

namespace TechPCStore.Forms
{
    public partial class FrmMenuPrincipal : Form
    {
        private Panel pnlSuperior;
        private Panel pnlCentral;
        private Panel pnlMenu;

        public FrmMenuPrincipal()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            
            Color colorPrimario = ColorTranslator.FromHtml("#dc3545");      

            this.Size = new Size(1200, 700);
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = ColorTranslator.FromHtml("#f0f2f5");
            this.Text = "TechPCStore - Sistema de Gestión";
            this.FormClosing += FrmMenuPrincipal_FormClosing;

            
            pnlSuperior = new Panel();
            pnlSuperior.Dock = DockStyle.Top;
            pnlSuperior.Height = 70;
            pnlSuperior.BackColor = colorPrimario;
            this.Controls.Add(pnlSuperior);

            Label lblBienvenida = new Label();
            lblBienvenida.Text = $"Bienvenido, {SesionActual.UsuarioActual.NombreCompleto}";
            lblBienvenida.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblBienvenida.ForeColor = Color.White;
            lblBienvenida.AutoSize = true;
            lblBienvenida.Location = new Point(20, 12);
            pnlSuperior.Controls.Add(lblBienvenida);

            Label lblSubtitulo = new Label();
            lblSubtitulo.Text = "Sistema de Gestión TechPCStore";
            lblSubtitulo.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(20, 40);
            pnlSuperior.Controls.Add(lblSubtitulo);

            
            pnlCentral = new Panel();
            pnlCentral.Dock = DockStyle.Fill;
            pnlCentral.Padding = new Padding(20);
            pnlCentral.BackColor = Color.White;
            this.Controls.Add(pnlCentral);

            pnlMenu = new Panel();
            pnlMenu.Dock = DockStyle.Top;
            pnlMenu.Height = 75;
            pnlMenu.BackColor = colorPrimario;
            pnlMenu.Padding = new Padding(15);
            this.Controls.Add(pnlMenu);

            
            int posX = 20;
            CrearBotonMenu("👥CLIENTES", posX, colorPrimario, AbrirClientes); posX += 190;
            CrearBotonMenu("📦PRODUCTOS", posX, colorPrimario, AbrirProductos); posX += 190;
            CrearBotonMenu("🚚PROVEEDORES", posX, colorPrimario, AbrirProveedores); posX += 190;
            CrearBotonMenu("🛒PEDIDOS", posX, colorPrimario, AbrirPedidos); posX += 190;
            CrearBotonMenu("📊REPORTES", posX, colorPrimario, AbrirReportes); posX += 190;

            if (SesionActual.EsAdministrador())
            {
                CrearBotonMenu("👤USUARIOS", posX, colorPrimario, AbrirUsuarios);
            }

            MostrarPantallaInicio();
        }

        private void CrearBotonMenu(string texto, int x, Color colorTema, EventHandler clickHandler)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Size = new Size(170, 45);
            btn.Location = new Point(x, 15);
            btn.BackColor = Color.White;
            btn.ForeColor = colorTema;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Click += clickHandler;

            
            btn.MouseEnter += (s, e) => {
                btn.BackColor = colorTema;
                btn.ForeColor = Color.White;
            };
            btn.MouseLeave += (s, e) => {
                btn.BackColor = Color.White;
                btn.ForeColor = colorTema;
            };

            pnlMenu.Controls.Add(btn);
        }
        private void MostrarPantallaInicio()
        {
            pnlCentral.Controls.Clear();

            Label lblInicio = new Label();
            lblInicio.Text = "Seleccione una opción del menú para comenzar";
            lblInicio.Font = new Font("Segoe UI", 18, FontStyle.Regular);
            lblInicio.ForeColor = Color.Gray;
            lblInicio.AutoSize = true;
            lblInicio.Location = new Point(
                (pnlCentral.Width - 450) / 2,
                (pnlCentral.Height - 50) / 2
            );
            pnlCentral.Controls.Add(lblInicio);
        }

        private void AbrirFormularioEnPanel(Form formulario)
        {
            pnlCentral.Controls.Clear();
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            pnlCentral.Controls.Add(formulario);
            formulario.Show();
        }

        private void AbrirClientes(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FrmClientes());
        }

        private void AbrirProductos(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FrmProductos());
        }

        private void AbrirProveedores(object sender, EventArgs e)
        {
            MessageBox.Show("Formulario de Proveedores en desarrollo", "Info");
        }

        private void AbrirPedidos(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new FrmPedidos());
        }

        private void AbrirReportes(object sender, EventArgs e)
        {
            MessageBox.Show("Formulario de Reportes en desarrollo", "Info");
        }

        private void AbrirUsuarios(object sender, EventArgs e)
        {
            MessageBox.Show("Formulario de Usuarios en desarrollo", "Info");
        }

        private void FrmMenuPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("¿Desea cerrar el sistema?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SesionActual.CerrarSesion();
                Application.Exit();
            }
            else
            {
                e.Cancel = true;
            }
        }
    }
}
