namespace FarmaciaFront
{
    partial class EditarMedicamento
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblPrecioCosto = new System.Windows.Forms.Label();
            this.numPrecioCosto = new System.Windows.Forms.NumericUpDown();
            this.lblFechaAlta = new System.Windows.Forms.Label();
            this.dtpFechaAlta = new System.Windows.Forms.DateTimePicker();
            this.lblStock = new System.Windows.Forms.Label();
            this.numStock = new System.Windows.Forms.NumericUpDown();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnEditarStock = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecioCosto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            this.SuspendLayout();

            // lblId
            this.lblId.Location = new System.Drawing.Point(12, 15);
            this.lblId.Text = "ID:";
            this.lblId.Size = new System.Drawing.Size(120, 20);

            // txtId
            this.txtId.Location = new System.Drawing.Point(140, 12);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(200, 20);

            // lblNombre
            this.lblNombre.Location = new System.Drawing.Point(12, 45);
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Size = new System.Drawing.Size(120, 20);

            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(140, 42);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(300, 20);

            // lblDescripcion
            this.lblDescripcion.Location = new System.Drawing.Point(12, 78);
            this.lblDescripcion.Text = "Descripción:";
            this.lblDescripcion.Size = new System.Drawing.Size(120, 20);

            // txtDescripcion
            this.txtDescripcion.Location = new System.Drawing.Point(140, 75);
            this.txtDescripcion.Multiline = true;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(300, 60);

            // lblPrecioCosto
            this.lblPrecioCosto.Location = new System.Drawing.Point(12, 150);
            this.lblPrecioCosto.Text = "Precio Costo:";
            this.lblPrecioCosto.Size = new System.Drawing.Size(120, 20);

            // numPrecioCosto
            this.numPrecioCosto.Location = new System.Drawing.Point(140, 148);
            this.numPrecioCosto.Name = "numPrecioCosto";
            this.numPrecioCosto.DecimalPlaces = 2;
            this.numPrecioCosto.Maximum = 999999.99M;
            this.numPrecioCosto.Size = new System.Drawing.Size(150, 20);

            // lblFechaAlta
            this.lblFechaAlta.Location = new System.Drawing.Point(12, 183);
            this.lblFechaAlta.Text = "Fecha Alta:";
            this.lblFechaAlta.Size = new System.Drawing.Size(120, 20);

            // dtpFechaAlta
            this.dtpFechaAlta.Location = new System.Drawing.Point(140, 180);
            this.dtpFechaAlta.Name = "dtpFechaAlta";
            this.dtpFechaAlta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaAlta.Size = new System.Drawing.Size(150, 20);

            // lblStock
            this.lblStock.Location = new System.Drawing.Point(12, 216);
            this.lblStock.Text = "Stock:";
            this.lblStock.Size = new System.Drawing.Size(120, 20);

            // numStock
            this.numStock.Location = new System.Drawing.Point(140, 214);
            this.numStock.Name = "numStock";
            this.numStock.Maximum = 9999;
            this.numStock.Size = new System.Drawing.Size(100, 20);

            // btnEditarStock
            this.btnEditarStock.Location = new System.Drawing.Point(250, 212);
            this.btnEditarStock.Name = "btnEditarStock";
            this.btnEditarStock.Size = new System.Drawing.Size(100, 25);
            this.btnEditarStock.Text = "Editar Stock";
            this.btnEditarStock.Visible = false;
            this.btnEditarStock.Click += new System.EventHandler(this.btnEditarStock_Click);

            // btnCerrar
            this.btnCerrar.Location = new System.Drawing.Point(300, 260);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(80, 30);
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);

            // EditarMedicamento
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 310);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.txtDescripcion);
            this.Controls.Add(this.lblPrecioCosto);
            this.Controls.Add(this.numPrecioCosto);
            this.Controls.Add(this.lblFechaAlta);
            this.Controls.Add(this.dtpFechaAlta);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.numStock);
            this.Controls.Add(this.btnEditarStock);
            this.Controls.Add(this.btnCerrar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "EditarMedicamento";
            this.Text = "Editar Medicamento";
            this.Load += new System.EventHandler(this.EditarMedicamento_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numPrecioCosto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblPrecioCosto;
        private System.Windows.Forms.NumericUpDown numPrecioCosto;
        private System.Windows.Forms.Label lblFechaAlta;
        private System.Windows.Forms.DateTimePicker dtpFechaAlta;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown numStock;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnEditarStock;
    }
}
