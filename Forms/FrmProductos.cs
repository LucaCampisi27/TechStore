using System;
using System.Windows.Forms;
using System.Drawing;
using TechPCStore.DAO;
using TechPCStore.Models;
using System.Linq;

namespace TechPCStore.Forms
{
    public partial class FrmProductos : Form
    {
        private DataGridView dgvProductos;
        private TextBox txtBuscar;
        private ComboBox cboCategoria;
        private Button btnNuevo, btnEditar, btnEliminar, btnRefrescar, btnBajoStock;
        private ProductoDAO dao;

        public FrmProductos()
        {
            InitializeComponent();
            dao = new ProductoDAO();
            ConfigurarFormulario();
            CargarProductos();

        }

        
        private void ConfigurarPlaceholder(TextBox txt, string placeholder)
        {
            txt.Text = placeholder;
            txt.ForeColor = Color.Gray;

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
        private void ConfigurarFormulario()
        {
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            // Título
            Label lblTitulo = new Label();
            lblTitulo.Text = "Gestión de Productos";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = ColorTranslator.FromHtml("#dc3545");
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            // TextBox Buscar
            txtBuscar = new TextBox();
            txtBuscar.Font = new Font("Segoe UI", 11);
            txtBuscar.Size = new Size(280, 30);
            txtBuscar.Location = new Point(20, 70);
            ConfigurarPlaceholder(txtBuscar, "🔍 Buscar producto...");
            txtBuscar.TextChanged += FiltrarProductos;
            this.Controls.Add(txtBuscar);

            // ComboBox Categoría
            cboCategoria = new ComboBox();
            cboCategoria.Font = new Font("Segoe UI", 11);
            cboCategoria.Size = new Size(180, 30);
            cboCategoria.Location = new Point(310, 70);
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Items.AddRange(new object[] {
                "Todas las categorías",
                "Periféricos",
                "Computadoras",
                "Componentes",
                "Almacenamiento",
                "Gabinetes"
            });
            cboCategoria.SelectedIndex = 0;
            cboCategoria.SelectedIndexChanged += FiltrarProductos;
            this.Controls.Add(cboCategoria);

            // Botón Stock Bajo
            btnBajoStock = new Button();
            btnBajoStock.Text = "⚠️ Stock Bajo";
            btnBajoStock.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnBajoStock.Size = new Size(130, 35);
            btnBajoStock.Location = new Point(500, 68);
            btnBajoStock.BackColor = ColorTranslator.FromHtml("#fd7e14");
            btnBajoStock.ForeColor = Color.White;
            btnBajoStock.FlatStyle = FlatStyle.Flat;
            btnBajoStock.FlatAppearance.BorderSize = 0;
            btnBajoStock.Cursor = Cursors.Hand;
            btnBajoStock.Click += BtnBajoStock_Click;
            this.Controls.Add(btnBajoStock);

            // Botones CRUD
            btnNuevo = CrearBoton("➕ NUEVO", this.Width - 570, "#28a745");
            btnEditar = CrearBoton("✏️ EDITAR", this.Width - 430, "#ffc107");
            btnEliminar = CrearBoton("🗑️ ELIMINAR", this.Width - 290, "#dc3545");
            btnRefrescar = CrearBoton("🔄 Refrescar", this.Width - 150, "#6c757d");

            btnNuevo.Click += BtnNuevo_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnRefrescar.Click += (s, e) => CargarProductos();

            this.Controls.Add(btnNuevo);
            this.Controls.Add(btnEditar);
            this.Controls.Add(btnEliminar);
            this.Controls.Add(btnRefrescar);

            // DataGridView
            dgvProductos = new DataGridView();
            dgvProductos.Location = new Point(20, 120);
            dgvProductos.Size = new Size(this.Width - 40, this.Height - 140);
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ConfigurarDataGridView(dgvProductos);

            // Doble clic para editar
            dgvProductos.CellDoubleClick += (s, e) => {
                if (e.RowIndex >= 0) BtnEditar_Click(s, e);
            };

            this.Controls.Add(dgvProductos);
        }

        private Button CrearBoton(string texto, int x, string colorHex)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Size = new Size(130, 35);
            btn.Location = new Point(x, 68);
            btn.BackColor = ColorTranslator.FromHtml(colorHex);
            btn.ForeColor = colorHex == "#ffc107" ? Color.Black : Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            return btn;
        }

        private void ConfigurarDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.GridColor = ColorTranslator.FromHtml("#e0e0e0");

            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#dc3545");
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgv.ColumnHeadersHeight = 40;
            dgv.EnableHeadersVisualStyles = false;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgv.DefaultCellStyle.Padding = new Padding(5);
            dgv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#dc3545"); // ✅ CAMBIADO
            dgv.DefaultCellStyle.SelectionForeColor = Color.White; // ✅ CAMBIADO
            dgv.RowTemplate.Height = 35;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f8f9fa");
        }
        private void CargarProductos()
        {
            try
            {
                var productos = dao.ObtenerTodos();
                dgvProductos.DataSource = productos;

                if (dgvProductos.Columns.Count > 0)
                {
                    dgvProductos.Columns["IdProducto"].HeaderText = "ID";
                    dgvProductos.Columns["IdProducto"].Width = 60;
                    dgvProductos.Columns["Nombre"].HeaderText = "Nombre";
                    dgvProductos.Columns["Categoria"].HeaderText = "Categoría";
                    dgvProductos.Columns["Categoria"].Width = 120;
                    dgvProductos.Columns["Precio"].HeaderText = "Precio";
                    dgvProductos.Columns["Precio"].DefaultCellStyle.Format = "C2";
                    dgvProductos.Columns["Precio"].Width = 100;
                    dgvProductos.Columns["Stock"].HeaderText = "Stock";
                    dgvProductos.Columns["Stock"].Width = 80;
                    dgvProductos.Columns["StockMinimo"].HeaderText = "Stock Mín.";
                    dgvProductos.Columns["StockMinimo"].Width = 90;
                    dgvProductos.Columns["NombreProveedor"].HeaderText = "Proveedor";
                    dgvProductos.Columns["Estado"].HeaderText = "Estado";
                    dgvProductos.Columns["Estado"].Width = 100;

                    // Ocultar columnas no necesarias
                    dgvProductos.Columns["IdProveedor"].Visible = false;
                    dgvProductos.Columns["Descripcion"].Visible = false;
                    dgvProductos.Columns["FechaRegistro"].Visible = false;
                }

                // Colorear stock bajo en rojo
                dgvProductos.CellFormatting += (s, e) =>
                {
                    if (dgvProductos.Columns[e.ColumnIndex].Name == "Stock")
                    {
                        if (dgvProductos.Rows[e.RowIndex].DataBoundItem is Producto producto)
                        {
                            if (producto.Stock <= producto.StockMinimo)
                            {
                                e.CellStyle.ForeColor = ColorTranslator.FromHtml("#dc3545");
                                e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
                            }
                            else
                            {
                                e.CellStyle.ForeColor = ColorTranslator.FromHtml("#28a745");
                                e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
                            }
                        }
                    }
                };

                this.Text = $"Productos - Total: {productos.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarProductos(object sender, EventArgs e)
        {
            try
            {
                var productos = dao.ObtenerTodos();

                // Filtrar por búsqueda
                if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
                {
                    string busqueda = txtBuscar.Text.ToLower();
                    productos = productos.Where(p =>
                        p.Nombre.ToLower().Contains(busqueda) ||
                        p.Categoria.ToLower().Contains(busqueda)
                    ).ToList();
                }

                // Filtrar por categoría
                if (cboCategoria.SelectedIndex > 0)
                {
                    string categoria = cboCategoria.SelectedItem.ToString();
                    productos = productos.Where(p => p.Categoria == categoria).ToList();
                }

                dgvProductos.DataSource = productos;
                this.Text = $"Productos - Resultados: {productos.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBajoStock_Click(object sender, EventArgs e)
        {
            try
            {
                var productosBajoStock = dao.ObtenerBajoStock();

                if (productosBajoStock.Count == 0)
                {
                    MessageBox.Show("No hay productos con stock bajo", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dgvProductos.DataSource = productosBajoStock;
                this.Text = $"Productos - Stock Bajo: {productosBajoStock.Count}";

                MessageBox.Show($"Se encontraron {productosBajoStock.Count} productos con stock bajo o agotado",
                    "Alerta de Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            FrmProductoEditar frm = new FrmProductoEditar();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarProductos();
                MessageBox.Show("Producto agregado exitosamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto para editar", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Producto producto = (Producto)dgvProductos.SelectedRows[0].DataBoundItem;
            FrmProductoEditar frm = new FrmProductoEditar(producto);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarProductos();
                MessageBox.Show("Producto actualizado exitosamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto para eliminar", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Producto producto = (Producto)dgvProductos.SelectedRows[0].DataBoundItem;

            DialogResult confirmacion = MessageBox.Show(
                $"¿Está seguro de marcar como descontinuado el producto '{producto.Nombre}'?\n\n" +
                "Esta acción marcará el producto como inactivo.",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                if (dao.Eliminar(producto.IdProducto))
                {
                    CargarProductos();
                    MessageBox.Show("Producto marcado como descontinuado", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}