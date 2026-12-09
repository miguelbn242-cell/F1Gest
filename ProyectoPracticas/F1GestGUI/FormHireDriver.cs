using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class FormHireDriver : Form
    {
        public IF1GestService Service { get; set; }

        public FormHireDriver()
        {
            InitializeComponent();
        }

        private void LoadAvailableDrivers(string selectedCode = null)
        {
            var availableDrivers = Service.GetDriversDisp().ToList();
            cmbDrivers.DataSource = null;
            cmbDrivers.DataSource = availableDrivers;
            cmbDrivers.DisplayMember = "Name";
            cmbDrivers.ValueMember = "Code";

            if (!string.IsNullOrWhiteSpace(selectedCode))
                cmbDrivers.SelectedValue = selectedCode;
            else
                cmbDrivers.SelectedIndex = -1;
        }

        private void FormHireDriver_Load(object sender, EventArgs e)
        {
            try
            {
                if (Service == null)
                {
                    MessageBox.Show("No se ha asignado el servicio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                LoadAvailableDrivers();

                cmbTeams.DataSource = Service.GetTeams().ToList();
                cmbTeams.DisplayMember = "Name";
                cmbTeams.SelectedIndex = -1;

                cmbRol.DataSource = Enum.GetValues(typeof(DriverRole));
                cmbRol.SelectedIndex = -1;

                dtpStartDate.Value = DateTime.Today;
                dtpEndDate.Value = DateTime.Today.AddYears(1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNewDriver_Click(object sender, EventArgs e)
        {
            try
            {
                using (var formAdd = new FormAddDriver())
                {
                    formAdd.Service = Service;
                    formAdd.ShowDialog(this);

                    LoadAvailableDrivers(formAdd.CreatedDriverCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar los pilotos: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnHireDriver_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbDrivers.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un piloto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbTeams.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un equipo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbRol.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un rol.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Driver driver = (Driver)cmbDrivers.SelectedItem;
                Team team = (Team)cmbTeams.SelectedItem;
                DriverRole role = (DriverRole)cmbRol.SelectedItem;
                DateTime start = dtpStartDate.Value.Date;
                DateTime endContract = dtpEndDate.Value.Date;

                Contract contract = new Contract(endContract, role, start, driver, team);
                Service.AddContract(contract);

                MessageBox.Show(
                    $"Piloto {driver.Name} contratado en {team.Name}.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al contratar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Equipo_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void cmbTeams_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}