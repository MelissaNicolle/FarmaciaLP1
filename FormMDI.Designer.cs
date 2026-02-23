namespace FarmaciaFront
{
    partial class FormMDI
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
            menuStrip1 = new MenuStrip();
            menuItemMedicamentos = new ToolStripMenuItem();
            menuMedicamentos = new ToolStripMenuItem();
            menuItemSalir = new ToolStripMenuItem();
            menuSalir = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuItemMedicamentos, menuItemSalir });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(933, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuItemMedicamentos
            // 
            menuItemMedicamentos.DropDownItems.AddRange(new ToolStripItem[] { menuMedicamentos });
            menuItemMedicamentos.Name = "menuItemMedicamentos";
            menuItemMedicamentos.Size = new Size(98, 20);
            menuItemMedicamentos.Text = "Medicamentos";
            // 
            // menuMedicamentos
            // 
            menuMedicamentos.Name = "menuMedicamentos";
            menuMedicamentos.Size = new Size(218, 22);
            menuMedicamentos.Text = "Administrar Medicamentos";
            menuMedicamentos.Click += menuMedicamentos_Click;
            // 
            // menuItemSalir
            // 
            menuItemSalir.DropDownItems.AddRange(new ToolStripItem[] { menuSalir });
            menuItemSalir.Name = "menuItemSalir";
            menuItemSalir.Size = new Size(60, 20);
            menuItemSalir.Text = "Archivo";
            // 
            // menuSalir
            // 
            menuSalir.Name = "menuSalir";
            menuSalir.Size = new Size(96, 22);
            menuSalir.Text = "Salir";
            menuSalir.Click += menuSalir_Click;
            // 
            // FormMDI
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(933, 519);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FormMDI";
            Text = "Farmacia - Menú Principal";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuItemMedicamentos;
        private System.Windows.Forms.ToolStripMenuItem menuMedicamentos;
        private System.Windows.Forms.ToolStripMenuItem menuItemSalir;
        private System.Windows.Forms.ToolStripMenuItem menuSalir;
    }
}
