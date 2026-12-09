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

            this.service = service
                ?? throw new ArgumentNullException(nameof(service));

            Text = "F1Gest";
            StartPosition = FormStartPosition.CenterScreen;

            ConfigureMainMenu();
        }

        private void ConfigureMainMenu()
        {
            TableLayoutPanel menu = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                AutoSize = false,
                Height = (int)(210 * DeviceDpi / 96F),
                ColumnCount = 3,
                RowCount = 3,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                Padding = new Padding(12),
                BackColor = System.Drawing.Color.FromArgb(18, 18, 22)
            };

            for (int i = 0; i < 3; i++)
            {
                menu.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100F / 3F));
            }

            for (int i = 0; i < 3; i++)
            {
                menu.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100F / 3F));
            }

            Button[] buttons =
            {
        btnOpenAddDriver,
        button1,
        button2,
        button3,
        btnReviewEvents,
        btnInvestigateEvents,
        btnRacePenalties

    };


            foreach (Button button in buttons)
            {
                button.AutoSize = false;
                button.MinimumSize = System.Drawing.Size.Empty;
                button.MaximumSize = System.Drawing.Size.Empty;
                button.Dock = DockStyle.Fill;
                button.Margin = new Padding(8);

                button.BackColor =
                    System.Drawing.Color.FromArgb(24, 24, 28);

                button.ForeColor = System.Drawing.Color.White;
                button.Font = button2.Font;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 1;

                button.FlatAppearance.BorderColor =
                    System.Drawing.Color.FromArgb(225, 6, 0);

                button.FlatAppearance.MouseOverBackColor =
                    System.Drawing.Color.FromArgb(185, 4, 0);

                button.FlatAppearance.MouseDownBackColor =
                    System.Drawing.Color.FromArgb(140, 4, 0);

                button.UseVisualStyleBackColor = false;
                button.Cursor = Cursors.Hand;
            }

            menu.Controls.Add(btnOpenAddDriver, 0, 0);
            menu.Controls.Add(button1, 0, 1);
            menu.Controls.Add(button2, 1, 0);
            menu.Controls.Add(button3, 1, 1);
            menu.Controls.Add(btnReviewEvents, 2, 0);
            menu.Controls.Add(btnInvestigateEvents, 2, 1);
            menu.Controls.Add(btnRacePenalties, 0, 2);
            menu.SetColumnSpan(btnRacePenalties, 3);

            Controls.Add(menu);
            menu.BringToFront();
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
                formHire.Service = service; 
                formHire.ShowDialog();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (var frmPart = new FormManageParticipations())
            {
                frmPart.Service = service; 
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

        private void btnReviewEvents_Click(object sender, EventArgs e)
        {
            using (var form = new FormReviewEvents(service))
            {
                form.ShowDialog(this);
            }

        }

        private void btnInvestigateEvents_Click(object sender, EventArgs e)
        {
            using (var form = new FormInvestigateEvents(service))
            {
                form.ShowDialog(this);
            }
        }

        private void btnRacePenalties_Click(object sender, EventArgs e)
        {
            using (var form = new FormRacePenalties(service))
            {
                form.ShowDialog(this);
            }
        }
    }
}