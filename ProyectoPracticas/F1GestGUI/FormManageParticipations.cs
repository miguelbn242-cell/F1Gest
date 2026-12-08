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
            ApplyF1Theme();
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

        private void ApplyF1Theme()
        {
            // Ventana principal
            this.Text = "INSCRIBIR PILOTO EN CARRERA (CU3)";
            this.ClientSize = new Size(760, 480);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(18, 18, 22);
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // Cabecera roja F1
            Panel pnlHeader = new Panel
            {
                BackColor = Color.FromArgb(225, 6, 0),
                Dock = DockStyle.Top,
                Height = 52
            };
            Label lblTitle = new Label
            {
                Text = "INSCRIBIR PILOTO EN CARRERA",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(24, 12)
            };
            pnlHeader.Controls.Add(lblTitle);
            this.Controls.Add(pnlHeader);

            // Panel central oscuro
            Panel pnlCard = new Panel
            {
                BackColor = Color.FromArgb(32, 28, 32),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(30, 72),
                Size = new Size(700, 328)
            };
            this.Controls.Add(pnlCard);

            // Etiquetas
            Label lblRace = new Label
            {
                Text = "Carrera prevista",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(22, 20)
            };
            Label lblAvailable = new Label
            {
                Text = "Pilotos disponibles",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(22, 62)
            };
            Label lblCurrent = new Label
            {
                Text = "Pilotos inscritos",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(368, 62)
            };
            pnlCard.Controls.Add(lblRace);
            pnlCard.Controls.Add(lblAvailable);
            pnlCard.Controls.Add(lblCurrent);

            // ComboBox de carreras
            cmbRaces.Parent = pnlCard;
            cmbRaces.Location = new Point(160, 16);
            cmbRaces.Size = new Size(518, 26);
            cmbRaces.BackColor = Color.FromArgb(45, 45, 50);
            cmbRaces.ForeColor = Color.White;
            cmbRaces.FlatStyle = FlatStyle.Flat;
            cmbRaces.Font = new Font("Segoe UI", 10F);
            cmbRaces.FormattingEnabled = true;
            cmbRaces.Format += (s, ev) =>
            {
                if (ev.ListItem is Race r)
                {
                    string circuitName = r.Circuit != null ? r.Circuit.Name : "Carrera";
                    ev.Value = $"{circuitName} ({r.Date:dd/MM/yyyy})";
                }
            };

            // ListBox disponibles
            lstAvailableParticipations.Parent = pnlCard;
            lstAvailableParticipations.Location = new Point(22, 86);
            lstAvailableParticipations.Size = new Size(310, 182);
            lstAvailableParticipations.BackColor = Color.FromArgb(45, 45, 50);
            lstAvailableParticipations.ForeColor = Color.White;
            lstAvailableParticipations.BorderStyle = BorderStyle.FixedSingle;
            lstAvailableParticipations.Font = new Font("Segoe UI", 9.5F);
            lstAvailableParticipations.FormattingEnabled = true;
            lstAvailableParticipations.Format += (s, ev) =>
            {
                if (ev.ListItem is Participation p)
                {
                    string driverName = p.Contract?.Driver?.Name ?? "Piloto";
                    string teamName = p.Contract?.Team?.Name ?? "Equipo";
                    ev.Value = $"{driverName} - {teamName}";
                }
            };

            // ListBox inscritos
            lstCurrentParticipations.Parent = pnlCard;
            lstCurrentParticipations.Location = new Point(368, 86);
            lstCurrentParticipations.Size = new Size(310, 182);
            lstCurrentParticipations.BackColor = Color.FromArgb(45, 45, 50);
            lstCurrentParticipations.ForeColor = Color.White;
            lstCurrentParticipations.BorderStyle = BorderStyle.FixedSingle;
            lstCurrentParticipations.Font = new Font("Segoe UI", 9.5F);
            lstCurrentParticipations.FormattingEnabled = true;
            lstCurrentParticipations.Format += (s, ev) =>
            {
                if (ev.ListItem is Participation p)
                {
                    string driverName = p.Contract?.Driver?.Name ?? "Piloto";
                    string teamName = p.Contract?.Team?.Name ?? "Equipo";
                    ev.Value = $"{driverName} - {teamName}";
                }
            };

            // Botón Inscribir (button1)
            btnAddParticipation.Parent = pnlCard;
            btnAddParticipation.Text = "INSCRIBIR";
            btnAddParticipation.Location = new Point(22, 278);
            btnAddParticipation.Size = new Size(310, 36);
            btnAddParticipation.BackColor = Color.FromArgb(225, 6, 0);
            btnAddParticipation.ForeColor = Color.White;
            btnAddParticipation.FlatStyle = FlatStyle.Flat;
            btnAddParticipation.FlatAppearance.BorderSize = 0;
            btnAddParticipation.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // Botón Quitar inscripción
            btnRemoveParticipation.Parent = pnlCard;
            btnRemoveParticipation.Text = "QUITAR INSCRIPCIÓN";
            btnRemoveParticipation.Location = new Point(368, 278);
            btnRemoveParticipation.Size = new Size(310, 36);
            btnRemoveParticipation.BackColor = Color.FromArgb(75, 75, 80);
            btnRemoveParticipation.ForeColor = Color.White;
            btnRemoveParticipation.FlatStyle = FlatStyle.Flat;
            btnRemoveParticipation.FlatAppearance.BorderSize = 0;
            btnRemoveParticipation.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // Botón Cerrar con margen inferior
            btnClose.Parent = this;
            btnClose.Text = "CERRAR";
            btnClose.Location = new Point(590, 418);
            btnClose.Size = new Size(140, 38);
            btnClose.BackColor = Color.FromArgb(75, 75, 80);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClose.BringToFront();
        }
    }

}