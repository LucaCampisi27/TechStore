using System;
using System.Windows.Forms;
using System.Drawing;
using TechPCStore.DAO;
using TechPCStore.Models;

namespace TechPCStore.Forms
{
    public partial class FrmClienteEditar : Form
    {
        private TextBox txtNombre, txtTelefono, txtEmail, txtDireccion;
        private Button btnGuardar, btnCancelar;
        private ClienteDAO dao;
        private Cliente clienteActual;
        private bool esNuevo;

        public FrmClienteEditar(Cliente cliente = null)
        {
            InitializeComponent();
            dao = new ClienteDAO();
            clienteActual = cliente;
            esNuevo = cliente == null;
            ConfigurarFormulario();

            if (!esNuevo)
            {
                CargarDatos();
            }
        }

        private void ConfigurarFormulario()
        {
            this.Size = new Size(550, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Text = esNuevo ? "Nuevo Cliente" : "Editar Cliente";

            // Panel superior con título
            Panel pnlTitulo = new Panel();
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Height = 70;
            pnlTitulo.BackColor = ColorTranslator.FromHtml("#dc3545");
            this.Controls.Add(pnlTitulo);

            Label lblTitulo = new Label();
            lblTitulo.Text = esNuevo ? "➕ Nuevo Cliente" : "✏️ Editar Cliente";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 20);
            pnlTitulo.Controls.Add(lblTitulo);

            // Nombre
            Label lblNombre = new Label();
            lblNombre.Text = "Nombre Completo: *";
            lblNombre.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblNombre.Location = new Point(30, 100);
            lblNombre.AutoSize = true;
            this.Controls.Add(lblNombre);

            txtNombre = new TextBox();
            txtNombre.Font = new Font("Segoe UI", 11);
            txtNombre.Size = new Size(480, 30);
            txtNombre.Location = new Point(30, 125);
            this.Controls.Add(txtNombre);

            // Teléfono
            Label lblTelefono = new Label();
            lblTelefono.Text = "Teléfono: *";
            lblTelefono.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTelefono.Location = new Point(30, 175);
            lblTelefono.AutoSize = true;
            this.Controls.Add(lblTelefono);

            txtTelefono = new TextBox();
            txtTelefono.Font = new Font("Segoe UI", 11);
            txtTelefono.Size = new Size(480, 30);
            txtTelefono.Location = new Point(30, 200);
            txtTelefono.Text = ""; // Puedes dejar el Text vacío o usar un comentario para indicar el propósito
            this.Controls.Add(txtTelefono);

            // Email
            Label lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblEmail.Location = new Point(30, 250);
            lblEmail.AutoSize = true;
            this.Controls.Add(lblEmail);

            txtEmail = new TextBox();
            txtEmail.Font = new Font("Segoe UI", 11);
            txtEmail.Size = new Size(480, 30);
            txtEmail.Location = new Point(30, 275);
            txtEmail.Text = ""; // Puedes dejar el Text vacío o usar un comentario para indicar el propósito
            this.Controls.Add(txtEmail);

            // Dirección
            Label lblDireccion = new Label();
            lblDireccion.Text = "Dirección:";
            lblDireccion.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDireccion.Location = new Point(30, 325);
            lblDireccion.AutoSize = true;
            this.Controls.Add(lblDireccion);

            txtDireccion = new TextBox();
            txtDireccion.Font = new Font("Segoe UI", 11);
            txtDireccion.Size = new Size(480, 30);
            txtDireccion.Location = new Point(30, 350);
            txtDireccion.Text = ""; // Puedes dejar el Text vacío o usar un comentario para indicar el propósito
            this.Controls.Add(txtDireccion);

            // Botón Guardar
            btnGuardar = new Button();
            btnGuardar.Text = "💾 GUARDAR";
            btnGuardar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnGuardar.Size = new Size(220, 45);
            btnGuardar.Location = new Point(30, 410);
            btnGuardar.BackColor = ColorTranslator.FromHtml("#28a745");
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);

            // Botón Cancelar
            btnCancelar = new Button();
            btnCancelar.Text = "❌ CANCELAR";
            btnCancelar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCancelar.Size = new Size(220, 45);
            btnCancelar.Location = new Point(260, 410);
            btnCancelar.BackColor = ColorTranslator.FromHtml("#6c757d");
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnCancelar);

            // Focus en el primer campo
            txtNombre.Focus();
        }

        private void CargarDatos()
        {
            txtNombre.Text = clienteActual.Nombre;
            txtTelefono.Text = clienteActual.Telefono;
            txtEmail.Text = clienteActual.Email;
            txtDireccion.Text = clienteActual.Direccion;
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del cliente", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Ingrese el teléfono del cliente", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            // Crear objeto Cliente
            Cliente cliente = new Cliente
            {
                Nombre = txtNombre.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Direccion = txtDireccion.Text.Trim()
            };

            bool resultado;
            if (esNuevo)
            {
                resultado = dao.Insertar(cliente);
            }
            else
            {
                cliente.IdCliente = clienteActual.IdCliente;
                resultado = dao.Actualizar(cliente);
            }

            if (resultado)
            {
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}