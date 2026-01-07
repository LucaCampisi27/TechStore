using System;
using System.Windows.Forms;
using System.Drawing;
using TechPCStore.DAO;
using TechPCStore.Models;
using System.Collections.Generic;

namespace TechPCStore.Forms
{
    public partial class FrmVerPedido : Form
    {
        private int idPedido;
        private PedidoDAO dao;
        private DataGridView dgvDetalle;
        private Label lblCliente, lblFecha, lblEstado, lblTotal, lblObservaciones;
        private Button btnCerrar, btnCambiarEstado;
        private ComboBox cboNuevoEstado;
        private Pedido pedidoActual;

        public FrmVerPedido(int idPedido)
        {
            InitializeComponent();
            this.idPedido = idPedido;
            dao = new PedidoDAO();
            ConfigurarFormulario();
            CargarDatos();
        }

        private void ConfigurarFormulario()
        {
            this.Size = new Size(850, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Text = $"Detalle del Pedido #{idPedido}";

            // Panel superior
            Panel pnlTitulo = new Panel();
            pnlTitulo.Dock = DockStyle.Top;
            pnlTitulo.Height = 70;
            pnlTitulo.BackColor = ColorTranslator.FromHtml("#dc3545");
            this.Controls.Add(pnlTitulo);

            Label lblTitulo = new Label();
            lblTitulo.Text = $"📋 Pedido #{idPedido}";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 20);
            pnlTitulo.Controls.Add(lblTitulo);

            int y = 90;

            // Información del pedido
            lblCliente = new Label();
            lblCliente.Font = new Font("Segoe UI", 11);
            lblCliente.Location = new Point(30, y);
            lblCliente.Size = new Size(750, 25);
            this.Controls.Add(lblCliente);

            lblFecha = new Label();
            lblFecha.Font = new Font("Segoe UI", 11);
            lblFecha.Location = new Point(30, y + 30);
            lblFecha.Size = new Size(750, 25);
            this.Controls.Add(lblFecha);

            lblEstado = new Label();
            lblEstado.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblEstado.Location = new Point(30, y + 60);
            lblEstado.Size = new Size(750, 25);
            this.Controls.Add(lblEstado);

            lblObservaciones = new Label();
            lblObservaciones.Font = new Font("Segoe UI", 10);
            lblObservaciones.ForeColor = Color.Gray;
            lblObservaciones.Location = new Point(30, y + 95);
            lblObservaciones.Size = new Size(750, 40);
            this.Controls.Add(lblObservaciones);

            y += 150;

            // Cambiar estado
            Label lblCambiarEstado = new Label();
            lblCambiarEstado.Text = "Cambiar estado:";
            lblCambiarEstado.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCambiarEstado.Location = new Point(30, y);
            lblCambiarEstado.AutoSize = true;
            this.Controls.Add(lblCambiarEstado);

            cboNuevoEstado = new ComboBox();
            cboNuevoEstado.Font = new Font("Segoe UI", 10);
            cboNuevoEstado.Size = new Size(200, 30);
            cboNuevoEstado.Location = new Point(150, y - 3);
            cboNuevoEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNuevoEstado.Items.AddRange(new object[] {
                "Pendiente",
                "Procesando",
                "Completado",
                "Cancelado"
            });
            this.Controls.Add(cboNuevoEstado);

            btnCambiarEstado = new Button();
            btnCambiarEstado.Text = "✓ Actualizar";
            btnCambiarEstado.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCambiarEstado.Size = new Size(130, 30);
            btnCambiarEstado.Location = new Point(360, y - 3);
            btnCambiarEstado.BackColor = ColorTranslator.FromHtml("#17a2b8");
            btnCambiarEstado.ForeColor = Color.White;
            btnCambiarEstado.FlatStyle = FlatStyle.Flat;
            btnCambiarEstado.FlatAppearance.BorderSize = 0;
            btnCambiarEstado.Cursor = Cursors.Hand;
            btnCambiarEstado.Click += BtnCambiarEstado_Click;
            this.Controls.Add(btnCambiarEstado);

            y += 50;

            // Título detalle
            Label lblTituloDetalle = new Label();
            lblTituloDetalle.Text = "Detalle del Pedido:";
            lblTituloDetalle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTituloDetalle.ForeColor = ColorTranslator.FromHtml("#dc3545");
            lblTituloDetalle.Location = new Point(30, y);
            lblTituloDetalle.AutoSize = true;
            this.Controls.Add(lblTituloDetalle);

            y += 35;

            // DataGridView - SIN COLUMNAS MANUALES, SE AUTOGENERAN
            dgvDetalle = new DataGridView();
            dgvDetalle.Location = new Point(30, y);
            dgvDetalle.Size = new Size(780, 250);
            dgvDetalle.BackgroundColor = Color.White;
            dgvDetalle.BorderStyle = BorderStyle.FixedSingle;
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.RowTemplate.Height = 30;
            dgvDetalle.AutoGenerateColumns = true; // ✅ IMPORTANTE

            // Estilo
            dgvDetalle.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#dc3545");
            dgvDetalle.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDetalle.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvDetalle.EnableHeadersVisualStyles = false;
            dgvDetalle.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#dc3545");
            dgvDetalle.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvDetalle.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f8f9fa");

            this.Controls.Add(dgvDetalle);

            y += 265;

            // Total
            lblTotal = new Label();
            lblTotal.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTotal.ForeColor = ColorTranslator.FromHtml("#dc3545");
            lblTotal.Location = new Point(550, y);
            lblTotal.AutoSize = true;
            this.Controls.Add(lblTotal);

            y += 50;

            // Botón Cerrar
            btnCerrar = new Button();
            btnCerrar.Text = "✖ Cerrar";
            btnCerrar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCerrar.Size = new Size(780, 40);
            btnCerrar.Location = new Point(30, y);
            btnCerrar.BackColor = ColorTranslator.FromHtml("#6c757d");
            btnCerrar.ForeColor = Color.White;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.Click += (s, e) => this.Close();
            this.Controls.Add(btnCerrar);
        }

        private void CargarDatos()
        {
            try
            {
                // Obtener el pedido
                var pedidos = dao.ObtenerTodos();
                pedidoActual = pedidos.Find(p => p.IdPedido == idPedido);

                if (pedidoActual == null)
                {
                    MessageBox.Show("No se encontró el pedido", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                // Mostrar información del pedido
                lblCliente.Text = $"Cliente: {pedidoActual.NombreCliente}";
                lblFecha.Text = $"Fecha: {pedidoActual.Fecha.ToString("dd/MM/yyyy HH:mm")}";
                lblEstado.Text = $"Estado: {pedidoActual.Estado}";

                // Color del estado
                switch (pedidoActual.Estado)
                {
                    case "Completado":
                        lblEstado.ForeColor = ColorTranslator.FromHtml("#28a745");
                        break;
                    case "Pendiente":
                        lblEstado.ForeColor = ColorTranslator.FromHtml("#ffc107");
                        break;
                    case "Procesando":
                        lblEstado.ForeColor = ColorTranslator.FromHtml("#17a2b8");
                        break;
                    case "Cancelado":
                        lblEstado.ForeColor = ColorTranslator.FromHtml("#dc3545");
                        break;
                }

                // Observaciones
                if (!string.IsNullOrEmpty(pedidoActual.Observaciones))
                {
                    lblObservaciones.Text = $"Observaciones: {pedidoActual.Observaciones}";
                }
                else
                {
                    lblObservaciones.Text = "Sin observaciones";
                }

                lblTotal.Text = $"TOTAL: {pedidoActual.Total.ToString("C2")}";

                // Seleccionar estado actual en combo
                int indexEstado = cboNuevoEstado.FindStringExact(pedidoActual.Estado);
                if (indexEstado >= 0)
                {
                    cboNuevoEstado.SelectedIndex = indexEstado;
                }

                // Cargar detalle del pedido
                List<DetallePedido> detalles = dao.ObtenerDetalle(idPedido);

                if (detalles != null && detalles.Count > 0)
                {
                    // Limpiar DataSource primero
                    dgvDetalle.DataSource = null;

                    // Asignar nuevo DataSource
                    dgvDetalle.DataSource = detalles;

                    // ✅ ESPERAR A QUE SE CREEN LAS COLUMNAS
                    Application.DoEvents();

                    // Configurar columnas solo si existen
                    ConfigurarColumnasDetalle();

                    this.Text = $"Detalle del Pedido #{idPedido} - {detalles.Count} producto(s)";
                }
                else
                {
                    MessageBox.Show("El pedido no tiene productos asociados", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos:\n{ex.Message}\n\nDetalles:\n{ex.StackTrace}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasDetalle()
        {
            try
            {
                // Esperar a que el DataGridView termine de procesar
                dgvDetalle.Refresh();

                // Verificar que hay columnas
                if (dgvDetalle.Columns.Count == 0)
                {
                    return; // No hay columnas aún
                }

                // Ocultar columnas IDs de forma segura
                foreach (DataGridViewColumn col in dgvDetalle.Columns)
                {
                    if (col.Name == "IdDetalle" || col.Name == "IdPedido" || col.Name == "IdProducto")
                    {
                        col.Visible = false;
                    }
                }

                // Configurar cada columna de forma segura
                foreach (DataGridViewColumn col in dgvDetalle.Columns)
                {
                    switch (col.Name)
                    {
                        case "NombreProducto":
                            col.HeaderText = "Producto";
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                            break;

                        case "Cantidad":
                            col.HeaderText = "Cantidad";
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                            col.Width = 100;
                            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            break;

                        case "PrecioUnitario":
                            col.HeaderText = "Precio Unitario";
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                            col.Width = 130;
                            col.DefaultCellStyle.Format = "C2";
                            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            break;

                        case "Subtotal":
                            col.HeaderText = "Subtotal";
                            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                            col.Width = 130;
                            col.DefaultCellStyle.Format = "C2";
                            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                // Si falla, solo mostrar advertencia pero continuar
                System.Diagnostics.Debug.WriteLine($"Error al configurar columnas: {ex.Message}");
            }
        }
        private void BtnCambiarEstado_Click(object sender, EventArgs e)
        {
            if (cboNuevoEstado.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un estado", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nuevoEstado = cboNuevoEstado.SelectedItem.ToString();

            if (nuevoEstado == pedidoActual.Estado)
            {
                MessageBox.Show("El estado seleccionado es el mismo que el actual", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                $"¿Está seguro de cambiar el estado del pedido de '{pedidoActual.Estado}' a '{nuevoEstado}'?",
                "Confirmar cambio",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    if (dao.ActualizarEstado(idPedido, nuevoEstado))
                    {
                        MessageBox.Show("Estado actualizado correctamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDatos(); // Recargar para mostrar el nuevo estado
                    }
                    else
                    {
                        MessageBox.Show("No se pudo actualizar el estado", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar estado: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}