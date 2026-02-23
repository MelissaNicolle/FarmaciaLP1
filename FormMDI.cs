using System;
using System.Drawing;
using System.Windows.Forms;

namespace FarmaciaFront
{
    public partial class FormMDI : Form
    {
        public FormMDI()
        {
            InitializeComponent();
            CrearPanelBienvenida();
        }

        private void CrearPanelBienvenida()
        {
    
            Panel panelBienvenida = new Panel();
            panelBienvenida.BackColor = Color.FromArgb(0, 120, 180); // Azul farmacia
            panelBienvenida.Dock = DockStyle.Fill;
            panelBienvenida.Name = "panelBienvenida";


            Label lblIcono = new Label();
            lblIcono.Text = "✚";
            lblIcono.Font = new Font("Arial", 80, FontStyle.Bold);
            lblIcono.ForeColor = Color.FromArgb(0, 200, 80); // Verde farmacia
            lblIcono.AutoSize = true;
            lblIcono.BackColor = Color.Transparent;
            lblIcono.Location = new Point(0, 0); // se reposiciona en el evento

            Label lblTitulo = new Label();
            lblTitulo.Text = "Sistema de Gestión";
            lblTitulo.Font = new Font("Arial", 28, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;

            Label lblSubtitulo = new Label();
            lblSubtitulo.Text = "Farmacia";
            lblSubtitulo.Font = new Font("Arial", 22, FontStyle.Regular);
            lblSubtitulo.ForeColor = Color.FromArgb(200, 235, 255); // Celeste claro
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.Transparent;


            Label lblLinea = new Label();
            lblLinea.BackColor = Color.FromArgb(200, 235, 255);
            lblLinea.Height = 2;
            lblLinea.Width = 400;


            Label lblBienvenida = new Label();
            lblBienvenida.Text = "Seleccione una opción del menú para comenzar";
            lblBienvenida.Font = new Font("Arial", 11, FontStyle.Italic);
            lblBienvenida.ForeColor = Color.FromArgb(200, 235, 255);
            lblBienvenida.AutoSize = true;
            lblBienvenida.BackColor = Color.Transparent;

         
            panelBienvenida.Controls.Add(lblIcono);
            panelBienvenida.Controls.Add(lblTitulo);
            panelBienvenida.Controls.Add(lblSubtitulo);
            panelBienvenida.Controls.Add(lblLinea);
            panelBienvenida.Controls.Add(lblBienvenida);


            panelBienvenida.Resize += (s, e) =>
            {
                int centroX = panelBienvenida.Width / 2;
                int centroY = panelBienvenida.Height / 2;

                lblIcono.Location = new Point(
                    centroX - lblIcono.Width / 2,
                    centroY - 180);

                lblTitulo.Location = new Point(
                    centroX - lblTitulo.Width / 2,
                    centroY - 70);

                lblSubtitulo.Location = new Point(
                    centroX - lblSubtitulo.Width / 2,
                    centroY - 20);

                lblLinea.Location = new Point(
                    centroX - lblLinea.Width / 2,
                    centroY + 20);

                lblBienvenida.Location = new Point(
                    centroX - lblBienvenida.Width / 2,
                    centroY + 40);
            };

            this.Controls.Add(panelBienvenida);
            panelBienvenida.BringToFront();

            this.MdiChildActivate += (s, e) =>
            {
                panelBienvenida.Visible = (this.ActiveMdiChild == null);
            };
        }

        private void menuMedicamentos_Click(object sender, EventArgs e)
        {
            MedicamentoAdministracion formMedicamentos = new MedicamentoAdministracion();
            formMedicamentos.MdiParent = this;
            formMedicamentos.Show();
        }

        private void menuSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}