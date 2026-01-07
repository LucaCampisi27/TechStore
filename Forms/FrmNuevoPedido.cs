using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using TechPCStore.DAO;
using TechPCStore.Models;

namespace TechPCStore.Forms
{
    public partial class FrmNuevoPedido : Form
    {
        private ComboBox cboCliente, cboProducto;
        private DateTimePicker dtpFecha;
        private NumericUpDown nudCantidad;
        private Button btnAgregar, btnGuardar, btnCancelar, btnEliminarItem;
        private DataGridView dgvDetalle;
        private Label lblTotal, lblStockDisponible;

        private ClienteDAO clienteDAO;
        private ProductoDAO productoDAO;
        private PedidoDAO pedidoDAO;

        private List<DetallePedido> detalles;
        private decimal totalPedido = 0;

        public FrmNuevoPedido()
        {
            InitializeComponent();
            clienteDAO = new ClienteDAO();
            productoDAO = new ProductoDAO();
            pedidoDAO = new PedidoDAO();
            detalles = new List<DetallePedido>();
            ConfigurarFormulario();
            CargarCombos();
        }

        private void ConfigurarFormulario()
        {
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Text = "Nuevo Pedido";

            // Panel superior
            Panel pnlTitulo = new Panel();
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Height = 70;
            pnlTitulo.BackColor = ColorTranslator.FromHtml("#dc3545");
            this.Controls.Add(pnlTitulo);

            Label lblTitulo = new Label();
            lblTitulo.Text = "🛒 Nuevo Pedido";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 20);
            pnlTitulo.Controls.Add(lblTitulo);

            int y = 90;

            // Cliente
            Label lblCliente = new Label();
            lblCliente.Text = "Cliente: *";
            lblCliente.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCliente.Location = new Point(30, y);
            lblCliente.AutoSize = true;
            this.Controls.Add(lblCliente);

            cboCliente = new ComboBox();
            cboCliente.Font = new Font("Segoe UI", 11);
            cboCliente.Size = new Size(500, 30);
            cboCliente.Location = new Point(30, y + 25);
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(cboCliente);

            // Fecha
            Label lblFecha = new Label();
            lblFecha.Text = "Fecha:";
            lblFecha.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFecha.Location = new Point(560, y);
            lblFecha.AutoSize = true;
            this.Controls.Add(lblFecha);

            dtpFecha = new DateTimePicker();
            dtpFecha.Font = new Font("Segoe UI", 11);
            dtpFecha.Size = new Size(280, 30);
            dtpFecha.Location = new Point(560, y + 25);
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            this.Controls.Add(dtpFecha);

            y += 80;

            // Separador
            Label lblSeparador = new Label();
            lblSeparador.Text = "Agregar Productos al Pedido";
            lblSeparador.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblSeparador.ForeColor = ColorTranslator.FromHtml("#dc3545");
            lblSeparador.AutoSize = true;
            lblSeparador.Location = new Point(30, y);
            this.Controls.Add(lblSeparador);

            y += 35;

            // Producto
            Label lblProducto = new Label();
            lblProducto.Text = "Producto:";
            lblProducto.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblProducto.Location = new Point(30, y);
            lblProducto.AutoSize = true;
            this.Controls.Add(lblProducto);

            cboProducto = new ComboBox();
            cboProducto.Font = new Font("Segoe UI", 11);
            cboProducto.Size = new Size(450, 30);
            cboProducto.Location = new Point(30, y + 25);
            cboProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducto.SelectedIndexChanged += CboProducto_SelectedIndexChanged;
            this.Controls.Add(cboProducto);

            // Stock disponible
            lblStockDisponible = new Label();
            lblStockDisponible.Text = "Stock: -";
            lblStockDisponible.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblStockDisponible.ForeColor = ColorTranslator.FromHtml("#28a745");
            lblStockDisponible.Location = new Point(490, y + 30);
            lblStockDisponible.AutoSize = true;
            this.Controls.Add(lblStockDisponible);

            // Cantidad
            Label lblCantidad = new Label();
            lblCantidad.Text = "Cantidad:";
            lblCantidad.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCantidad.Location = new Point(610, y);
            lblCantidad.AutoSize = true;
            this.Controls.Add(lblCantidad);

            nudCantidad = new NumericUpDown();
            nudCantidad.Font = new Font("Segoe UI", 11);
            nudCantidad.Size = new Size(120, 30);
            nudCantidad.Location = new Point(610, y + 25);
            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 1000;
            nudCantidad.Value = 1;
            this.Controls.Add(nudCantidad);

            // Botón Agregar
            btnAgregar = new Button();
            btnAgregar.Text = "➕ Agregar";
            btnAgregar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAgregar.Size = new Size(120, 35);
            btnAgregar.Location = new Point(740, y + 23);
            btnAgregar.BackColor = ColorTranslator.FromHtml("#28a745");
            btnAgregar.ForeColor = Color.White;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.Click += BtnAgregar_Click;
            this.Controls.Add(btnAgregar);

            y += 80;

            // DataGridView Detalle
            dgvDetalle = new DataGridView();
            dgvDetalle.Location = new Point(30, y);
            dgvDetalle.Size = new Size(830, 280);
            dgvDetalle.BackgroundColor = Color.White;
            dgvDetalle.BorderStyle = BorderStyle.FixedSingle;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.ColumnHeadersHeight = 35;
            dgvDetalle.RowTemplate.Height = 30;

            // Columnas
            dgvDetalle.Columns.Add("IdProducto", "ID");
            dgvDetalle.Columns["IdProducto"].Width = 50;
            dgvDetalle.Columns["IdProducto"].Visible = false;

            dgvDetalle.Columns.Add("NombreProducto", "Producto");
            dgvDetalle.Columns.Add("PrecioUnitario", "Precio Unit.");
            dgvDetalle.Columns["PrecioUnitario"].Width = 120;
            dgvDetalle.Columns["PrecioUnitario"].DefaultCellStyle.Format = "C2";

            dgvDetalle.Columns.Add("Cantidad", "Cantidad");
            dgvDetalle.Columns["Cantidad"].Width = 100;

            dgvDetalle.Columns.Add("Subtotal", "Subtotal");
            dgvDetalle.Columns["Subtotal"].Width = 120;
            dgvDetalle.Columns["Subtotal"].DefaultCellStyle.Format = "C2";

            DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
            btnEliminar.Name = "btnEliminar";
            btnEliminar.HeaderText = "Acción";
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.UseColumnTextForButtonValue = true;
            btnEliminar.Width = 100;
            dgvDetalle.Columns.Add(btnEliminar);

            dgvDetalle.CellClick += DgvDetalle_CellClick;
            this.Controls.Add(dgvDetalle);

            y += 295;

            // Total
            lblTotal = new Label();
            lblTotal.Text = "TOTAL: $0.00";
            lblTotal.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTotal.ForeColor = ColorTranslator.FromHtml("#dc3545");
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(600, y);
            this.Controls.Add(lblTotal);

            y += 50;

            // Botones finales
            btnGuardar = new Button();
            btnGuardar.Text = "💾 GUARDAR PEDIDO";
            btnGuardar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnGuardar.Size = new Size(400, 45);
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
            btnCancelar.Size = new Size(400, 45);
            btnCancelar.Location = new Point(460, y);
            btnCancelar.BackColor = ColorTranslator.FromHtml("#6c757d");
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnCancelar);
        }

        private void CargarCombos()
        {
            try
            {
                // Cargar clientes
                var clientes = clienteDAO.ObtenerTodos();
                cboCliente.DataSource = clientes;
                cboCliente.DisplayMember = "Nombre";
                cboCliente.ValueMember = "IdCliente";

                if (clientes.Count > 0)
                    cboCliente.SelectedIndex = 0;

                // Cargar productos
                var productos = productoDAO.ObtenerTodos();
                cboProducto.DataSource = productos;
                cboProducto.DisplayMember = "Nombre";
                cboProducto.ValueMember = "IdProducto";

                if (productos.Count > 0)
                    cboProducto.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProducto.SelectedItem != null)
            {
                Producto producto = (Producto)cboProducto.SelectedItem;
                int stock = productoDAO.ObtenerStock(producto.IdProducto);

                lblStockDisponible.Text = $"Stock disponible: {stock}";
                lblStockDisponible.ForeColor = stock > 0 ?
                    ColorTranslator.FromHtml("#28a745") :
                    ColorTranslator.FromHtml("#dc3545");

                nudCantidad.Maximum = stock > 0 ? stock : 0;
                nudCantidad.Value = stock > 0 ? 1 : 0;
            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (cboProducto.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un producto", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Producto producto = (Producto)cboProducto.SelectedItem;
            int cantidad = (int)nudCantidad.Value;

            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a 0", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar stock disponible
            if (!productoDAO.VerificarStock(producto.IdProducto, cantidad))
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {productoDAO.ObtenerStock(producto.IdProducto)}",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar si ya existe el producto en el detalle
            var existente = detalles.Find(d => d.IdProducto == producto.IdProducto);
            if (existente != null)
            {
                MessageBox.Show("El producto ya está en el pedido. Elimínelo primero si desea cambiar la cantidad.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Agregar al detalle
            DetallePedido detalle = new DetallePedido
            {
                IdProducto = producto.IdProducto,
                NombreProducto = producto.Nombre,
                Cantidad = cantidad,
                PrecioUnitario = producto.Precio,
                Subtotal = cantidad * producto.Precio
            };

            detalles.Add(detalle);
            ActualizarGrilla();

            MessageBox.Show("Producto agregado al pedido", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ActualizarGrilla()
        {
            dgvDetalle.Rows.Clear();
            totalPedido = 0;

            foreach (var detalle in detalles)
            {
                dgvDetalle.Rows.Add(
                    detalle.IdProducto,
                    detalle.NombreProducto,
                    detalle.PrecioUnitario,
                    detalle.Cantidad,
                    detalle.Subtotal
                );
                totalPedido += detalle.Subtotal;
            }

            lblTotal.Text = $"TOTAL: {totalPedido.ToString("C2")}";
        }

        private void DgvDetalle_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvDetalle.Columns["btnEliminar"].Index && e.RowIndex >= 0)
            {
                DialogResult resultado = MessageBox.Show(
                    "¿Desea eliminar este producto del pedido?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    detalles.RemoveAt(e.RowIndex);
                    ActualizarGrilla();
                }
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (cboCliente.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un cliente", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCliente.Focus();
                return;
            }

            if (detalles.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto al pedido", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Verificar stock nuevamente antes de guardar
            foreach (var detalle in detalles)
            {
                if (!productoDAO.VerificarStock(detalle.IdProducto, detalle.Cantidad))
                {
                    MessageBox.Show($"Stock insuficiente para: {detalle.NombreProducto}\n" +
                        $"Disponible: {productoDAO.ObtenerStock(detalle.IdProducto)}",
                        "Error de Stock", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            try
            {
                // Crear pedido
                Pedido pedido = new Pedido
                {
                    Fecha = dtpFecha.Value,
                    IdCliente = (int)cboCliente.SelectedValue,
                    Estado = "Pendiente",
                    Total = totalPedido
                };

                // Insertar pedido
                int idPedido = pedidoDAO.InsertarPedido(pedido);

                if (idPedido > 0)
                {
                    bool todosOk = true;

                    // Insertar detalles y actualizar stock
                    foreach (var detalle in detalles)
                    {
                        detalle.IdPedido = idPedido;

                        // Insertar detalle
                        if (!pedidoDAO.InsertarDetalle(detalle))
                        {
                            todosOk = false;
                            break;
                        }

                        // ✅ ACTUALIZAR STOCK DEL PRODUCTO
                        if (!productoDAO.ActualizarStock(detalle.IdProducto, detalle.Cantidad))
                        {
                            MessageBox.Show($"Error al actualizar stock de: {detalle.NombreProducto}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            todosOk = false;
                            break;
                        }
                    }

                    if (todosOk)
                    {
                        MessageBox.Show(
                            $"Pedido #{idPedido} creado exitosamente\n" +
                            $"Total: {totalPedido.ToString("C2")}\n" +
                            $"Stock actualizado correctamente",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar pedido: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}