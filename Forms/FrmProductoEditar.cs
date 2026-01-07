using System;
using System.Windows.Forms;
using System.Drawing;
using TechPCStore.DAO;
using TechPCStore.Models;

namespace TechPCStore.Forms
{
    public partial class FrmProductoEditar : Form
    {
        private TextBox txtNombre, txtDescripcion;
        private ComboBox cboCategoria, cboProveedor;
        private NumericUpDown nudPrecio, nudStock, nudStockMinimo;
        private Button btnGuardar, btnCancelar;
        private ProductoDAO dao;
        private Producto productoActual;
        private bool esNuevo;

        public FrmProductoEditar(Producto producto = null)
        {
            InitializeComponent();
            dao = new ProductoDAO();
            productoActual = producto;
            esNuevo = producto == null;
            ConfigurarFormulario();
            CargarCombos();

            if (!esNuevo)
            {
                CargarDatos();
            }
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void ConfigurarFormulario()
        {
            this.Size = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Text = esNuevo ? "Nuevo Producto" : "Editar Producto";

            // Panel superior
            Panel pnlTitulo = new Panel();
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Height = 70;
            pnlTitulo.BackColor = ColorTranslator.FromHtml("#dc3545");
            this.Controls.Add(pnlTitulo);

            Label lblTitulo = new Label();
            lblTitulo.Text = esNuevo ? "➕ Nuevo Producto" : "✏️ Editar Producto";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 20);
            pnlTitulo.Controls.Add(lblTitulo);

            int y = 100;
            int espaciado = 75;

            // Nombre
            AgregarLabel("Nombre del Producto: *", 30, y);
            txtNombre = new TextBox();
            txtNombre.Font = new Font("Segoe UI", 11);
            txtNombre.Size = new Size(620, 30);
            txtNombre.Location = new Point(30, y + 25);
            this.Controls.Add(txtNombre);

            y += espaciado;

            // Categoría y Proveedor (en la misma fila)
            AgregarLabel("Categoría: *", 30, y);
            cboCategoria = new ComboBox();
            cboCategoria.Font = new Font("Segoe UI", 11);
            cboCategoria.Size = new Size(290, 30);
            cboCategoria.Location = new Point(30, y + 25);
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Items.AddRange(new object[] {
                "Periféricos",
                "Computadoras",
                "Componentes",
                "Almacenamiento",
                "Gabinetes"
            });
            this.Controls.Add(cboCategoria);

            AgregarLabel("Proveedor: *", 360, y);
            cboProveedor = new ComboBox();
            cboProveedor.Font = new Font("Segoe UI", 11);
            cboProveedor.Size = new Size(290, 30);
            cboProveedor.Location = new Point(360, y + 25);
            cboProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(cboProveedor);

            y += espaciado;

            // Precio, Stock y Stock Mínimo (en la misma fila)
            AgregarLabel("Precio: *", 30, y);
            nudPrecio = new NumericUpDown();
            nudPrecio.Font = new Font("Segoe UI", 11);
            nudPrecio.Size = new Size(180, 30);
            nudPrecio.Location = new Point(30, y + 25);
            nudPrecio.Maximum = 999999;
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.ThousandsSeparator = true;
            this.Controls.Add(nudPrecio);

            AgregarLabel("Stock: *", 240, y);
            nudStock = new NumericUpDown();
            nudStock.Font = new Font("Segoe UI", 11);
            nudStock.Size = new Size(180, 30);
            nudStock.Location = new Point(240, y + 25);
            nudStock.Maximum = 99999;
            this.Controls.Add(nudStock);

            AgregarLabel("Stock Mínimo:", 450, y);
            nudStockMinimo = new NumericUpDown();
            nudStockMinimo.Font = new Font("Segoe UI", 11);
            nudStockMinimo.Size = new Size(200, 30);
            nudStockMinimo.Location = new Point(450, y + 25);
            nudStockMinimo.Maximum = 9999;
            nudStockMinimo.Value = 5;
            this.Controls.Add(nudStockMinimo);

            y += espaciado;

            // Descripción
            AgregarLabel("Descripción:", 30, y);
            txtDescripcion = new TextBox();
            txtDescripcion.Font = new Font("Segoe UI", 11);
            txtDescripcion.Size = new Size(620, 80);
            txtDescripcion.Location = new Point(30, y + 25);
            txtDescripcion.Multiline = true;
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            this.Controls.Add(txtDescripcion);

            y += 120;

            // Botones
            btnGuardar = new Button();
            btnGuardar.Text = "💾 GUARDAR";
            btnGuardar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnGuardar.Size = new Size(300, 45);
            btnGuardar.Location = new Point(30, y);
            btnGuardar.BackColor = ColorTranslator.FromHtml("#28a745");
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += BtnGuardar_Click;
            this.Controls.Add(btnGuardar);

            btnCancelar = new Button();
            btnCancelar.Text = "❌ CANCELAR";
            btnCancelar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCancelar.Size = new Size(300, 45);
            btnCancelar.Location = new Point(350, y);
            btnCancelar.BackColor = ColorTranslator.FromHtml("#6c757d");
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnCancelar);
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

        private void CargarCombos()
        {
            try
            {
                // Cargar proveedores desde la BD usando ProveedorDAO
                ProveedorDAO proveedorDAO = new ProveedorDAO();
                var proveedores = proveedorDAO.ObtenerTodos();

                if (proveedores.Count > 0)
                {
                    cboProveedor.DataSource = proveedores;
                    cboProveedor.DisplayMember = "Nombre";
                    cboProveedor.ValueMember = "IdProveedor";
                    cboProveedor.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("No hay proveedores registrados en el sistema.\n\n" +
                        "Por favor, agregue al menos un proveedor antes de crear productos.",
                        "Advertencia",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos()
        {
            txtNombre.Text = productoActual.Nombre;
            txtDescripcion.Text = productoActual.Descripcion;

            // Seleccionar categoría
            int indexCategoria = cboCategoria.FindStringExact(productoActual.Categoria);
            if (indexCategoria >= 0)
            {
                cboCategoria.SelectedIndex = indexCategoria;
            }

            nudPrecio.Value = productoActual.Precio;
            nudStock.Value = productoActual.Stock;
            nudStockMinimo.Value = productoActual.StockMinimo;

            // Seleccionar proveedor
            if (cboProveedor.DataSource != null)
            {
                for (int i = 0; i < cboProveedor.Items.Count; i++)
                {
                    Proveedor prov = (Proveedor)cboProveedor.Items[i];
                    if (prov.IdProveedor == productoActual.IdProveedor)
                    {
                        cboProveedor.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (cboCategoria.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione una categoría", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboProveedor.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un proveedor", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudPrecio.Value <= 0)
            {
                MessageBox.Show("Ingrese un precio válido", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Crear objeto Producto
            Proveedor proveedorSeleccionado = (Proveedor)cboProveedor.SelectedItem;

            Producto producto = new Producto
            {
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Categoria = cboCategoria.SelectedItem.ToString(),
                Precio = nudPrecio.Value,
                Stock = (int)nudStock.Value,
                StockMinimo = (int)nudStockMinimo.Value,
                IdProveedor = proveedorSeleccionado.IdProveedor
            };

            bool resultado;
            if (esNuevo)
            {
                resultado = dao.Insertar(producto);
            }
            else
            {
                producto.IdProducto = productoActual.IdProducto;
                resultado = dao.Actualizar(producto);
            }

            if (resultado)
            {
                this.DialogResult = DialogResult.OK;
            }

        }
    }
}