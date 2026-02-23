using System;
using System.Windows.Forms;
using FarmaciaNegocio;

namespace FarmaciaFront
{
    public partial class EditarStock : Form
    {
        private int _idMedicamento;
        private MedicamentoNegocio _negocio = new MedicamentoNegocio();

        public EditarStock(int idMedicamento)
        {
            InitializeComponent();
            _idMedicamento = idMedicamento;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                int cantidad = (int)numCantidad.Value;
                bool sumar = rbSumar.Checked;

                _negocio.ModificarStock(_idMedicamento, cantidad, sumar);

                string operacion = sumar ? "sumado" : "restado";
                MessageBox.Show($"Se ha {operacion} {cantidad} unidades al stock correctamente.",
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Stock insuficiente",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar el stock: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
