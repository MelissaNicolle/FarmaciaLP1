using System;
using System.Windows.Forms;
using FarmaciaEntidades;
using FarmaciaNegocio;

namespace FarmaciaFront
{
    public partial class MedicamentoAdministracion : Form
    {
        private MedicamentoNegocio _negocio = new MedicamentoNegocio();

        public MedicamentoAdministracion()
        {
            InitializeComponent();
        }

        private void MedicamentoAdministracion_Load(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            try
            {
                var listaMedicamentos = _negocio.Listar();
                medicamentoBindingSource.DataSource = listaMedicamentos;
                dgvMedicamentos.DataSource = medicamentoBindingSource;

                // Mostrar cantidad total
                lblTotal.Text = $"Total de medicamentos: {_negocio.ContarMedicamentos()}";

                // Configurar columnas visibles y sus encabezados
                dgvMedicamentos.Columns["IdMedicamento"].HeaderText = "ID";
                dgvMedicamentos.Columns["NombreMedicamento"].HeaderText = "Nombre";
                dgvMedicamentos.Columns["DescripcionMedicamento"].HeaderText = "Descripción";
                dgvMedicamentos.Columns["PrecioCostoMedicamento"].HeaderText = "Precio Costo";
                dgvMedicamentos.Columns["FechaAltaMedicamento"].HeaderText = "Fecha Alta";
                dgvMedicamentos.Columns["StockMedicamento"].HeaderText = "Stock";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los medicamentos: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            if (dgvMedicamentos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un medicamento para consultar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el medicamento seleccionado del BindingSource
            Medicamento medicamentoSeleccionado = (Medicamento)medicamentoBindingSource.Current;

            EditarMedicamento formEditar = new EditarMedicamento(medicamentoSeleccionado, ModoFormulario.Consulta);
            formEditar.ShowDialog();

            // Recargar por si se modificó el stock desde EditarStock
            CargarGrilla();
        }

        private void btnConsultarTodos_Click(object sender, EventArgs e)
        {
            txtFiltro.Clear();
            CargarGrilla();
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            try
            {
                var listaFiltrada = _negocio.ListarPorFiltro(txtFiltro.Text);
                medicamentoBindingSource.DataSource = listaFiltrada;
                lblTotal.Text = $"Total de medicamentos: {listaFiltrada.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
