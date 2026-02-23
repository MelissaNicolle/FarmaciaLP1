using System;
using System.Windows.Forms;
using FarmaciaEntidades;

namespace FarmaciaFront
{
    public partial class EditarMedicamento : Form
    {
        private Medicamento _medicamento;
        private ModoFormulario _modo;

        public EditarMedicamento(Medicamento medicamento, ModoFormulario modo)
        {
            InitializeComponent();
            _medicamento = medicamento;
            _modo = modo;
        }

        private void EditarMedicamento_Load(object sender, EventArgs e)
        {
            ConfigurarSegunModo();
            CargarDatos();
        }

        private void ConfigurarSegunModo()
        {
            // Titulo del form segun el modo
            this.Text = $"Medicamento - Modo: {_modo}";

            // En modo Consulta los campos son solo lectura
            if (_modo == ModoFormulario.Consulta)
            {
                txtNombre.ReadOnly = true;
                txtDescripcion.ReadOnly = true;
                numPrecioCosto.Enabled = false;
                dtpFechaAlta.Enabled = false;
                numStock.Enabled = false;

                // Mostrar boton de EditarStock
                btnEditarStock.Visible = true;
            }
        }

        private void CargarDatos()
        {
            if (_medicamento == null) return;

            txtId.Text = _medicamento.IdMedicamento.ToString();
            txtNombre.Text = _medicamento.NombreMedicamento;
            txtDescripcion.Text = _medicamento.DescripcionMedicamento;
            numPrecioCosto.Value = _medicamento.PrecioCostoMedicamento;
            dtpFechaAlta.Value = _medicamento.FechaAltaMedicamento;
            numStock.Value = _medicamento.StockMedicamento;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEditarStock_Click(object sender, EventArgs e)
        {
            EditarStock formStock = new EditarStock(_medicamento.IdMedicamento);
            formStock.ShowDialog();

            // Actualizar el stock mostrado si cambió
            numStock.Value = _medicamento.StockMedicamento;
        }
    }
}
