namespace FarmaciaFront
{
    partial class MedicamentoAdministracion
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
            this.components = new System.ComponentModel.Container();
            this.dgvMedicamentos = new System.Windows.Forms.DataGridView();
            this.medicamentoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnConsultar = new System.Windows.Forms.Button();
            this.btnConsultarTodos = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblFiltro = new System.Windows.Forms.Label();
            this.txtFiltro = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicamentos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.medicamentoBindingSource)).BeginInit();
            this.SuspendLayout();

            // dgvMedicamentos
            this.dgvMedicamentos.Anchor = ((System.Windows.Forms.AnchorStyles)(
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right));
            this.dgvMedicamentos.AutoGenerateColumns = true;
            this.dgvMedicamentos.DataSource = this.medicamentoBindingSource;
            this.dgvMedicamentos.ReadOnly = true;
            this.dgvMedicamentos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicamentos.MultiSelect = false;
            this.dgvMedicamentos.AllowUserToAddRows = false;
            this.dgvMedicamentos.Location = new System.Drawing.Point(12, 70);
            this.dgvMedicamentos.Name = "dgvMedicamentos";
            this.dgvMedicamentos.Size = new System.Drawing.Size(760, 280);
            this.dgvMedicamentos.TabIndex = 0;

            // medicamentoBindingSource
            this.medicamentoBindingSource.DataSource = typeof(FarmaciaEntidades.Medicamento);

            // lblFiltro
            this.lblFiltro.Location = new System.Drawing.Point(12, 12);
            this.lblFiltro.Name = "lblFiltro";
            this.lblFiltro.Size = new System.Drawing.Size(50, 23);
            this.lblFiltro.Text = "Filtrar:";

            // txtFiltro
            this.txtFiltro.Location = new System.Drawing.Point(65, 9);
            this.txtFiltro.Name = "txtFiltro";
            this.txtFiltro.Size = new System.Drawing.Size(250, 20);
            this.txtFiltro.TabIndex = 1;
            this.txtFiltro.TextChanged += new System.EventHandler(this.txtFiltro_TextChanged);

            // lblTotal
            this.lblTotal.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left);
            this.lblTotal.Location = new System.Drawing.Point(12, 365);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(300, 23);
            this.lblTotal.Text = "Total de medicamentos: 0";

            // btnConsultar
            this.btnConsultar.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnConsultar.Location = new System.Drawing.Point(580, 362);
            this.btnConsultar.Name = "btnConsultar";
            this.btnConsultar.Size = new System.Drawing.Size(90, 30);
            this.btnConsultar.TabIndex = 2;
            this.btnConsultar.Text = "Consultar";
            this.btnConsultar.UseVisualStyleBackColor = true;
            this.btnConsultar.Click += new System.EventHandler(this.btnConsultar_Click);

            // btnConsultarTodos
            this.btnConsultarTodos.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right);
            this.btnConsultarTodos.Location = new System.Drawing.Point(682, 362);
            this.btnConsultarTodos.Name = "btnConsultarTodos";
            this.btnConsultarTodos.Size = new System.Drawing.Size(90, 30);
            this.btnConsultarTodos.TabIndex = 3;
            this.btnConsultarTodos.Text = "Ver Todos";
            this.btnConsultarTodos.UseVisualStyleBackColor = true;
            this.btnConsultarTodos.Click += new System.EventHandler(this.btnConsultarTodos_Click);

            // MedicamentoAdministracion
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 401);
            this.Controls.Add(this.dgvMedicamentos);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.txtFiltro);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnConsultar);
            this.Controls.Add(this.btnConsultarTodos);
            this.Name = "MedicamentoAdministracion";
            this.Text = "Administrar Medicamentos";
            this.Load += new System.EventHandler(this.MedicamentoAdministracion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicamentos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.medicamentoBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvMedicamentos;
        private System.Windows.Forms.BindingSource medicamentoBindingSource;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnConsultarTodos;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.TextBox txtFiltro;
    }
}
