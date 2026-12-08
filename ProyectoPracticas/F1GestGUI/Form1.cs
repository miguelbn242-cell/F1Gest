using System;
using System.Windows.Forms;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class Form1 : Form
    {
        private readonly IF1GestService service;

        public Form1(IF1GestService service)
        {
            InitializeComponent();
            this.service = service ?? throw new ArgumentNullException(nameof(service));
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Aquí puedes cargar datos iniciales si lo necesitas

            this.BackgroundImage = Properties.Resources.fondo;
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void btnInitDB_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult confirm = MessageBox.Show(
                    "¿Deseas reinicializar los datos de la base de datos?",
                    "Confirmar inicialización",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    service.DBInitialization();
                    MessageBox.Show("Base de datos inicializada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Aviso del servicio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

   
        private void cU4ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cU3ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void guauQueEpicoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void holaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void holaToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void btnOpenAddDriver_Click(object sender, EventArgs e)
        {
            using (var frm = new FormAddDriver())
            {
                frm.Service = service;
                frm.ShowDialog();
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            using (var formHire = new FormHireDriver())
            {
                formHire.Service = service; // usa el mismo nombre de variable del servicio que tengas en NUEVO PILOTO
                formHire.ShowDialog();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (var frmPart = new FormManageParticipations())
            {
                frmPart.Service = service; // usa el mismo nombre de variable del servicio que tengas en NUEVO PILOTO
                frmPart.ShowDialog();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (var form = new FormAddEvent { Service = this.service })
            {
                form.ShowDialog(this);
            }
        }
    }
}