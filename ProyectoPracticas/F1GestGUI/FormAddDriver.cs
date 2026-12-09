using F1Gest.Entities;
using F1Gest.Services;
using F1GestGUI;
using System;
using System.Windows.Forms;

namespace F1GestGUI
{
    public partial class FormAddDriver : Form
    {
        public IF1GestService Service { get; set; }

        public string CreatedDriverCode { get; private set; }

        public FormAddDriver()
        {
            InitializeComponent();
        }

        private void FormAddDriverx_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void btnAddDriver_Click(object sender, EventArgs e)
        {
            try
            {
                if (Service == null)
                {
                    MessageBox.Show(
                        "No se ha inicializado el servicio.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                string code = txtDriverCode.Text.Trim();
                string name = txtDriverName.Text.Trim();
                string nationality = txtNationality.Text.Trim();
                int number = (int)nudNumber.Value;

                Driver driver = new Driver(code, name, nationality, number);
                Service.AddDriver(driver);
                CreatedDriverCode = driver.Code;

                MessageBox.Show(
                    "Piloto dado de alta correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtDriverCode.Clear();
                txtDriverName.Clear();
                txtNationality.Clear();
                nudNumber.Value = nudNumber.Minimum;
                txtDriverCode.Focus();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error inesperado: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtDriverName_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtDriverCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}