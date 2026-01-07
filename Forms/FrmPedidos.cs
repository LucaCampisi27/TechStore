using System;
using System.Windows.Forms;
using System.Drawing;
using TechPCStore.DAO;
using TechPCStore.Models;
using System.Linq;

namespace TechPCStore.Forms
{
    public partial class FrmPedidos : Form
    {
        private DataGridView dgvPedidos;
        private TextBox txtBuscar;
        private ComboBox cboEstado;
        private Button btnNuevo, btnVer, btnRefrescar;
        private PedidoDAO dao;

        public FrmPedidos()
        {
            InitializeComponent();
            dao = new PedidoDAO();
            ConfigurarFormulario();
            CargarPedidos();
        }

        private void ConfigurarFormulario()
        {
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            // Título
            Label lblTitulo = new Label();
            lblTitulo.Text = "Gestión de Pedidos";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = ColorTranslator.FromHtml("#dc3545");
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            // TextBox Buscar
            txtBuscar = new TextBox();
            txtBuscar.Font = new Font("Segoe UI", 11);
            txtBuscar.Size = new Size(250, 30);
            txtBuscar.Location = new Point(20, 70);
            txtBuscar.Text = "🔍 Buscar pedido...";
            txtBuscar.ForeColor = Color.Gray;
            ConfigurarPlaceholder(txtBuscar, "🔍 Buscar pedido...");
            this.Controls.Add(txtBuscar);

            // ComboBox Estado
            cboEstado = new ComboBox();
            cboEstado.Font = new Font("Segoe UI", 11);
            cboEstado.Size = new Size(180, 30);
            cboEstado.Location = new Point(280, 70);
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Items.AddRange(new object[] {
                "Todos los estados",
                "Pendiente",
                "Procesando",
                "Completado",
                "Cancelado"
            });
            cboEstado.SelectedIndex = 0;
            cboEstado.SelectedIndexChanged += FiltrarPedidos;
            this.Controls.Add(cboEstado);

            // Botones
            btnNuevo = new Button();
            btnNuevo.Text = "➕ NUEVO PEDIDO";
            btnNuevo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevo.Size = new Size(170, 35);
            btnNuevo.Location = new Point(this.Width - 360, 68);
            btnNuevo.BackColor = ColorTranslator.FromHtml("#28a745");
            btnNuevo.ForeColor = Color.White;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevo.Click += BtnNuevo_Click;
            this.Controls.Add(btnNuevo);

            btnRefrescar = new Button();
            btnRefrescar.Text = "🔄 Refrescar";
            btnRefrescar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRefrescar.Size = new Size(130, 35);
            btnRefrescar.Location = new Point(this.Width - 180, 68);
            btnRefrescar.BackColor = ColorTranslator.FromHtml("#6c757d");
            btnRefrescar.ForeColor = Color.White;
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.FlatAppearance.BorderSize = 0;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefrescar.Click += (s, e) => CargarPedidos();
            this.Controls.Add(btnRefrescar);

            // DataGridView
            dgvPedidos = new DataGridView();
            dgvPedidos.Location = new Point(20, 120);
            dgvPedidos.Size = new Size(this.Width - 40, this.Height - 140);
            dgvPedidos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ConfigurarDataGridView(dgvPedidos);

            // Agregar columna de botón Ver
            DataGridViewButtonColumn btnVerCol = new DataGridViewButtonColumn();
            btnVerCol.Name = "btnVer";
            btnVerCol.HeaderText = "Acciones";
            btnVerCol.Text = "👁️ Ver";
            btnVerCol.UseColumnTextForButtonValue = true;
            btnVerCol.Width = 100;
            dgvPedidos.Columns.Add(btnVerCol);

            dgvPedidos.CellClick += DgvPedidos_CellClick;
            dgvPedidos.CellDoubleClick += (s, e) => {
                if (e.RowIndex >= 0 && e.ColumnIndex != dgvPedidos.Columns["btnVer"].Index)
                {
                    VerDetallePedido(e.RowIndex);
                }
            };

            this.Controls.Add(dgvPedidos);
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
            dgv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#dc3545");
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.RowTemplate.Height = 35;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f8f9fa");
        }

        private void CargarPedidos()
        {
            try
            {
                var pedidos = dao.ObtenerTodos();
                dgvPedidos.DataSource = pedidos;

                if (dgvPedidos.Columns.Count > 1)
                {
                    dgvPedidos.Columns["IdPedido"].HeaderText = "ID";
                    dgvPedidos.Columns["IdPedido"].Width = 60;
                    dgvPedidos.Columns["Fecha"].HeaderText = "Fecha";
                    dgvPedidos.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvPedidos.Columns["Fecha"].Width = 140;
                    dgvPedidos.Columns["NombreCliente"].HeaderText = "Cliente";
                    dgvPedidos.Columns["Total"].HeaderText = "Total";
                    dgvPedidos.Columns["Total"].DefaultCellStyle.Format = "C2";
                    dgvPedidos.Columns["Total"].Width = 120;
                    dgvPedidos.Columns["Estado"].HeaderText = "Estado";
                    dgvPedidos.Columns["Estado"].Width = 120;

                    // Ocultar columnas
                    dgvPedidos.Columns["IdCliente"].Visible = false;
                    dgvPedidos.Columns["Observaciones"].Visible = false;

                    // Mover botón al final
                    dgvPedidos.Columns["btnVer"].DisplayIndex = dgvPedidos.Columns.Count - 1;
                }

                // Aplicar colores a estados
                dgvPedidos.CellFormatting += (s, e) =>
                {
                    if (dgvPedidos.Columns[e.ColumnIndex].Name == "Estado")
                    {
                        string estado = e.Value?.ToString();
                        switch (estado)
                        {
                            case "Completado":
                                e.CellStyle.BackColor = ColorTranslator.FromHtml("#28a745");
                                e.CellStyle.ForeColor = Color.White;
                                break;
                            case "Pendiente":
                                e.CellStyle.BackColor = ColorTranslator.FromHtml("#ffc107");
                                e.CellStyle.ForeColor = Color.Black;
                                break;
                            case "Procesando":
                                e.CellStyle.BackColor = ColorTranslator.FromHtml("#17a2b8");
                                e.CellStyle.ForeColor = Color.White;
                                break;
                            case "Cancelado":
                                e.CellStyle.BackColor = ColorTranslator.FromHtml("#dc3545");
                                e.CellStyle.ForeColor = Color.White;
                                break;
                        }
                        e.CellStyle.Font = new Font(e.CellStyle.Font, FontStyle.Bold);
                        e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                };

                this.Text = $"Pedidos - Total: {pedidos.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar pedidos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltrarPedidos(object sender, EventArgs e)
        {
            try
            {
                var pedidos = dao.ObtenerTodos();

                if (cboEstado.SelectedIndex > 0)
                {
                    string estado = cboEstado.SelectedItem.ToString();
                    pedidos = pedidos.Where(p => p.Estado == estado).ToList();
                }

                dgvPedidos.DataSource = pedidos;
                this.Text = $"Pedidos - Resultados: {pedidos.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            FrmNuevoPedido frm = new FrmNuevoPedido();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarPedidos();
                MessageBox.Show("Pedido creado exitosamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DgvPedidos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvPedidos.Columns["btnVer"].Index && e.RowIndex >= 0)
            {
                VerDetallePedido(e.RowIndex);
            }
        }

        private void VerDetallePedido(int rowIndex)
        {
            Pedido pedido = (Pedido)dgvPedidos.Rows[rowIndex].DataBoundItem;
            FrmVerPedido frm = new FrmVerPedido(pedido.IdPedido);
            frm.ShowDialog();
        }
    }
}