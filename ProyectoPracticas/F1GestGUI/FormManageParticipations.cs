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
    public partial class FormManageParticipations : Form
    {
        public IF1GestService Service { get; set; }

        public FormManageParticipations()
        {
            InitializeComponent();
        }

        private void FormManageParticipations_Load(object sender, EventArgs e)
        {
            try
            {
                if (Service == null)
                {
                    MessageBox.Show("No se ha asignado el servicio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                var pendingRaces = Service.GetPendingRace().ToList();
                cmbRaces.DataSource = null;
                cmbRaces.DataSource = pendingRaces;
                cmbRaces.DisplayMember = "Name";
                cmbRaces.SelectedIndex = -1;

                RefreshParticipationLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las carreras: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbRaces_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshParticipationLists();
        }

        private void RefreshParticipationLists()
        {
            lstAvailableParticipations.DataSource = null;
            lstCurrentParticipations.DataSource = null;

            Race selectedRace = cmbRaces.SelectedItem as Race;
            if (selectedRace == null || Service == null)
            {
                return;
            }

            lstAvailableParticipations.DataSource = Service.GetPossibleParticipations(selectedRace).ToList();
            lstCurrentParticipations.DataSource = Service.GetParticipations(selectedRace).ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRaces.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona primero una carrera.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (lstAvailableParticipations.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un piloto disponible para inscribir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Participation selectedParticipation = (Participation)lstAvailableParticipations.SelectedItem;
                Service.AddParticipation(selectedParticipation);

                RefreshParticipationLists();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inscribir al piloto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveParticipation_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbRaces.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona primero una carrera.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (lstCurrentParticipations.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un piloto inscrito para quitarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Participation selectedParticipation = (Participation)lstCurrentParticipations.SelectedItem;
                Service.RemoveParticipation(selectedParticipation);

                RefreshParticipationLists();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la participación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstCurrentParticipations_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstAvailableParticipations_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}