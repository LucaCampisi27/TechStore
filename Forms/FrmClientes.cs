using System;
using System.Windows.Forms;
using System.Drawing;
using TechPCStore.DAO;
using TechPCStore.Models;

namespace TechPCStore.Forms
{
    public partial class FrmClientes : Form
    {
        private DataGridView dgvClientes;
        private TextBox txtBuscar;
        private Button btnNuevo, btnEditar, btnEliminar, btnRefrescar;
        private ClienteDAO dao;

        public FrmClientes()
        {
            InitializeComponent();
            dao = new ClienteDAO();
            ConfigurarFormulario();
            CargarClientes();
        }

        private void ConfigurarFormulario()
        {
            this.BackColor = Color.White;
            this.Padding = new Padding(20);

            // Título
            Label lblTitulo = new Label();
            lblTitulo.Text = "Gestión de Clientes";
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = ColorTranslator.FromHtml("#dc3545");
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.AutoSize = true;
            this.Controls.Add(lblTitulo);

            // TextBox Buscar
            txtBuscar = new TextBox();
            txtBuscar.Font = new Font("Segoe UI", 11);
            txtBuscar.Size = new Size(350, 30);
            txtBuscar.Location = new Point(20, 70);
            txtBuscar.ForeColor = Color.Gray;
            txtBuscar.Text = "🔍 Buscar por nombre, email o teléfono...";
            txtBuscar.GotFocus += (s, e) => {
                if (txtBuscar.Text == "🔍 Buscar por nombre, email o teléfono...") {
                    txtBuscar.Text = "";
                    txtBuscar.ForeColor = Color.Black;
                }
            };
            txtBuscar.LostFocus += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtBuscar.Text)) {
                    txtBuscar.Text = "🔍 Buscar por nombre, email o teléfono...";
                    txtBuscar.ForeColor = Color.Gray;
                }
            };
            txtBuscar.TextChanged += TxtBuscar_TextChanged;
            this.Controls.Add(txtBuscar);

            // Botón Refrescar
            btnRefrescar = new Button();
            btnRefrescar.Text = "🔄 Refrescar";
            btnRefrescar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRefrescar.Size = new Size(120, 35);
            btnRefrescar.Location = new Point(380, 68);
            btnRefrescar.BackColor = ColorTranslator.FromHtml("#6c757d");
            btnRefrescar.ForeColor = Color.White;
            btnRefrescar.FlatStyle = FlatStyle.Flat;
            btnRefrescar.FlatAppearance.BorderSize = 0;
            btnRefrescar.Cursor = Cursors.Hand;
            btnRefrescar.Click += (s, e) => CargarClientes();
            this.Controls.Add(btnRefrescar);

            // Botón Nuevo
            btnNuevo = new Button();
            btnNuevo.Text = "➕ NUEVO";
            btnNuevo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnNuevo.Size = new Size(130, 35);
            btnNuevo.Location = new Point(this.Width - 430, 68);
            btnNuevo.BackColor = ColorTranslator.FromHtml("#28a745");
            btnNuevo.ForeColor = Color.White;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.Click += BtnNuevo_Click;
            btnNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.Controls.Add(btnNuevo);

            // Botón Editar
            btnEditar = new Button();
            btnEditar.Text = "✏️ EDITAR";
            btnEditar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnEditar.Size = new Size(130, 35);
            btnEditar.Location = new Point(this.Width - 290, 68);
            btnEditar.BackColor = ColorTranslator.FromHtml("#ffc107");
            btnEditar.ForeColor = Color.Black;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.Click += BtnEditar_Click;
            btnEditar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.Controls.Add(btnEditar);

            // Botón Eliminar
            btnEliminar = new Button();
            btnEliminar.Text = "🗑️ ELIMINAR";
            btnEliminar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnEliminar.Size = new Size(130, 35);
            btnEliminar.Location = new Point(this.Width - 150, 68);
            btnEliminar.BackColor = ColorTranslator.FromHtml("#dc3545");
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.Click += BtnEliminar_Click;
            btnEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.Controls.Add(btnEliminar);

            // DataGridView
            dgvClientes = new DataGridView();
            dgvClientes.Location = new Point(20, 120);
            dgvClientes.Size = new Size(this.Width - 40, this.Height - 140);
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.ReadOnly = true;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.MultiSelect = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.GridColor = ColorTranslator.FromHtml("#e0e0e0");

           
            dgvClientes.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#dc3545");
            dgvClientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClientes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvClientes.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            dgvClientes.ColumnHeadersHeight = 40;
            dgvClientes.EnableHeadersVisualStyles = false;

            dgvClientes.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvClientes.DefaultCellStyle.Padding = new Padding(5);
            dgvClientes.RowTemplate.Height = 35;

            dgvClientes.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f8f9fa");
            dgvClientes.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#dc3545");
            dgvClientes.DefaultCellStyle.SelectionForeColor = Color.White;

            // Doble clic para editar
            dgvClientes.CellDoubleClick += (s, e) => {
                if (e.RowIndex >= 0) BtnEditar_Click(s, e);
            };

            this.Controls.Add(dgvClientes);
        }

        private void CargarClientes()
        {
            try
            {
                var clientes = dao.ObtenerTodos();
                dgvClientes.DataSource = clientes;

                // Configurar columnas
                if (dgvClientes.Columns.Count > 0)
                {
                    dgvClientes.Columns["IdCliente"].HeaderText = "ID";
                    dgvClientes.Columns["IdCliente"].Width = 60;
                    dgvClientes.Columns["Nombre"].HeaderText = "Nombre Completo";
                    dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";
                    dgvClientes.Columns["Telefono"].Width = 120;
                    dgvClientes.Columns["Email"].HeaderText = "Email";
                    dgvClientes.Columns["Direccion"].HeaderText = "Dirección";
                    dgvClientes.Columns["Estado"].HeaderText = "Estado";
                    dgvClientes.Columns["Estado"].Width = 100;
                    dgvClientes.Columns["FechaRegistro"].HeaderText = "Fecha Registro";
                    dgvClientes.Columns["FechaRegistro"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvClientes.Columns["FechaRegistro"].Width = 120;
                }

                // Actualizar contador
                this.Text = $"Clientes - Total: {clientes.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                CargarClientes();
            }
            else
            {
                try
                {
                    var resultados = dao.Buscar(txtBuscar.Text);
                    dgvClientes.DataSource = resultados;
                    this.Text = $"Clientes - Resultados: {resultados.Count}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al buscar: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            FrmClienteEditar frm = new FrmClienteEditar();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarClientes();
                MessageBox.Show("Cliente agregado exitosamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un cliente para editar", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cliente cliente = (Cliente)dgvClientes.SelectedRows[0].DataBoundItem;
            FrmClienteEditar frm = new FrmClienteEditar(cliente);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarClientes();
                MessageBox.Show("Cliente actualizado exitosamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un cliente para eliminar", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cliente cliente = (Cliente)dgvClientes.SelectedRows[0].DataBoundItem;

            DialogResult confirmacion = MessageBox.Show(
                $"¿Está seguro de eliminar al cliente '{cliente.Nombre}'?\n\n" +
                "Esta acción marcará el cliente como inactivo.",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                if (dao.Eliminar(cliente.IdCliente))
                {
                    CargarClientes();
                    MessageBox.Show("Cliente eliminado correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}