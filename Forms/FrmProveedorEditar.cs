using System;
using System.Windows.Forms;
using System.Drawing;
using TechPCStore.DAO;
using TechPCStore.Models;

namespace TechPCStore.Forms
{
    public partial class FrmProveedorEditar : Form
    {
        private TextBox txtNombre, txtContacto, txtTelefono, txtEmail, txtDireccion;
        private Button btnGuardar, btnCancelar;
        private ProveedorDAO dao;
        private Proveedor proveedorActual;
        private bool esNuevo;
        
        public FrmProveedorEditar(Proveedor proveedor = null)
        {
            InitializeComponent();
            dao = new ProveedorDAO();
            proveedorActual = proveedor;
            esNuevo = proveedor == null;
            ConfigurarFormulario();
            
            if (!esNuevo)
            {
                CargarDatos();
            }
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(550, 550);
            this.Name = "FrmProveedorEditar";
            this.ResumeLayout(false);
        }
        
        private void ConfigurarFormulario()
        {
            this.Size = new Size(550, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Text = esNuevo ? "Nuevo Proveedor" : "Editar Proveedor";
            
            // Panel superior
            Panel pnlTitulo = new Panel();
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Height = 70;
            pnlTitulo.BackColor = ColorTranslator.FromHtml("#dc3545");
            this.Controls.Add(pnlTitulo);
            
            Label lblTitulo = new Label();
            lblTitulo.Text = esNuevo ? "Nuevo Proveedor" : "Editar Proveedor";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 20);
            pnlTitulo.Controls.Add(lblTitulo);
            
            int y = 100;
            int espaciado = 75;
            
            // Nombre
            AgregarLabel("Nombre del Proveedor: *", 30, y);
            txtNombre = new TextBox();
            txtNombre.Font = new Font("Segoe UI", 11);
            txtNombre.Size = new Size(480, 30);
            txtNombre.Location = new Point(30, y + 25);
            this.Controls.Add(txtNombre);
            
            y += espaciado;
            
            // Contacto
            AgregarLabel("Persona de Contacto:", 30, y);
            txtContacto = new TextBox();
            txtContacto.Font = new Font("Segoe UI", 11);
            txtContacto.Size = new Size(480, 30);
            txtContacto.Location = new Point(30, y + 25);
            txtContacto.Text = "Nombre del contacto en la empresa";
            txtContacto.ForeColor = Color.Gray;
            ConfigurarPlaceholder(txtContacto, "Nombre del contacto en la empresa");
            this.Controls.Add(txtContacto);
            
            y += espaciado;
            
            // Teléfono
            AgregarLabel("Teléfono:", 30, y);
            txtTelefono = new TextBox();
            txtTelefono.Font = new Font("Segoe UI", 11);
            txtTelefono.Size = new Size(480, 30);
            txtTelefono.Location = new Point(30, y + 25);
            txtTelefono.Text = "Ej: 3811234567";
            txtTelefono.ForeColor = Color.Gray;
            ConfigurarPlaceholder(txtTelefono, "Ej: 3811234567");
            this.Controls.Add(txtTelefono);
            
            y += espaciado;
            
            // Email
            AgregarLabel("Email:", 30, y);
            txtEmail = new TextBox();
            txtEmail.Font = new Font("Segoe UI", 11);
            txtEmail.Size = new Size(480, 30);
            txtEmail.Location = new Point(30, y + 25);
            txtEmail.Text = "proveedor@ejemplo.com";
            txtEmail.ForeColor = Color.Gray;
            ConfigurarPlaceholder(txtEmail, "proveedor@ejemplo.com");
            this.Controls.Add(txtEmail);
            
            y += espaciado;
            
            // Dirección
            AgregarLabel("Dirección:", 30, y);
            txtDireccion = new TextBox();
            txtDireccion.Font = new Font("Segoe UI", 11);
            txtDireccion.Size = new Size(480, 30);
            txtDireccion.Location = new Point(30, y + 25);
            txtDireccion.Text = "Calle y número";
            txtDireccion.ForeColor = Color.Gray;
            ConfigurarPlaceholder(txtDireccion, "Calle y número");
            this.Controls.Add(txtDireccion);
            
            y += 80;
            
            // Botón Guardar
            btnGuardar = new Button();
            btnGuardar.Text = "GUARDAR";
            btnGuardar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnGuardar.Size = new Size(220, 45);
            btnGuardar.Location = new Point(30, y);
            btnGuardar.BackColor = ColorTranslator.FromHtml("#28a745");
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);
            
            // Botón Cancelar
            btnCancelar = new Button();
            btnCancelar.Text = "CANCELAR";
            btnCancelar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCancelar.Size = new Size(220, 45);
            btnCancelar.Location = new Point(260, y);
            btnCancelar.BackColor = ColorTranslator.FromHtml("#6c757d");
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnCancelar);
            
            txtNombre.Focus();
        }
        
        private void AgregarLabel(string texto, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = texto;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            this.Controls.Add(lbl);
        }
        
        private void ConfigurarPlaceholder(TextBox txt, string placeholder)
        {
            txt.Enter += (s, e) => {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };
            
            txt.Leave += (s, e) => {
                if (string.IsNullOrWhiteSpace(txt.Text))
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };
        }
        
        private void CargarDatos()
        {
            txtNombre.Text = proveedorActual.Nombre;
            
            if (!string.IsNullOrEmpty(proveedorActual.Contacto))
            {
                txtContacto.Text = proveedorActual.Contacto;
                txtContacto.ForeColor = Color.Black;
            }
            
            if (!string.IsNullOrEmpty(proveedorActual.Telefono))
            {
                txtTelefono.Text = proveedorActual.Telefono;
                txtTelefono.ForeColor = Color.Black;
            }
            
            if (!string.IsNullOrEmpty(proveedorActual.Email))
            {
                txtEmail.Text = proveedorActual.Email;
                txtEmail.ForeColor = Color.Black;
            }
            
            if (!string.IsNullOrEmpty(proveedorActual.Direccion))
            {
                txtDireccion.Text = proveedorActual.Direccion;
                txtDireccion.ForeColor = Color.Black;
            }
        }
        
        private string ObtenerTexto(TextBox txt, string placeholder)
        {
            if (txt.Text == placeholder || txt.ForeColor == Color.Gray)
            {
                return "";
            }
            return txt.Text.Trim();
        }
        
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del proveedor", "Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }
            
            Proveedor proveedor = new Proveedor
            {
                Nombre = txtNombre.Text.Trim(),
                Contacto = ObtenerTexto(txtContacto, "Nombre del contacto en la empresa"),
                Telefono = ObtenerTexto(txtTelefono, "Ej: 3811234567"),
                Email = ObtenerTexto(txtEmail, "proveedor@ejemplo.com"),
                Direccion = ObtenerTexto(txtDireccion, "Calle y número")
            };
            
            bool resultado;
            if (esNuevo)
            {
                resultado = dao.Insertar(proveedor);
            }
            else
            {
                proveedor.IdProveedor = proveedorActual.IdProveedor;
                resultado = dao.Actualizar(proveedor);
            }
            
            if (resultado)
            {
                this.DialogResult = DialogResult.OK;
            }
        }
    }
}