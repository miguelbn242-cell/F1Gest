using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public class FormInvestigateEvents : Form
    {
        private readonly IF1GestService service;

        private readonly ComboBox cmbRaces = new ComboBox();
        private readonly ListBox lstEvents = new ListBox();
        private readonly TextBox txtDetails = new TextBox();
        private readonly Button btnInvestigate = new Button();
        private readonly Button btnDismiss = new Button();

        public FormInvestigateEvents(IF1GestService service)
        {
            this.service = service
                ?? throw new ArgumentNullException(nameof(service));

            Text = "INVESTIGAR EVENTO (CU6)";
            ClientSize = new Size(800, 490);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Controls.Add(new Label
            {
                Text = "Carrera",
                Location = new Point(20, 20),
                AutoSize = true
            });

            cmbRaces.Location = new Point(100, 16);
            cmbRaces.Size = new Size(680, 26);
            cmbRaces.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRaces.FormattingEnabled = true;
            cmbRaces.Format += (s, e) =>
            {
                if (e.ListItem is Race race)
                    e.Value =
                        $"{race.Circuit?.Name} ({race.Date:dd/MM/yyyy})";
            };

            Controls.Add(cmbRaces);

            Controls.Add(new Label
            {
                Text = "Eventos investigados pendientes de resolución",
                Location = new Point(20, 65),
                AutoSize = true
            });

            lstEvents.Location = new Point(20, 90);
            lstEvents.Size = new Size(350, 310);
            lstEvents.FormattingEnabled = true;
            lstEvents.Format += (s, e) =>
            {
                if (e.ListItem is Noted noted)
                    e.Value =
                        $"{noted.TimeStamp:dd/MM HH:mm:ss} — {noted.Description}";
            };

            Controls.Add(lstEvents);

            txtDetails.Location = new Point(390, 90);
            txtDetails.Size = new Size(390, 310);
            txtDetails.Multiline = true;
            txtDetails.ReadOnly = true;
            txtDetails.ScrollBars = ScrollBars.Vertical;
            Controls.Add(txtDetails);

            btnInvestigate.Text = "SIN SANCIÓN";
            btnInvestigate.Location = new Point(20, 425);
            btnInvestigate.Size = new Size(175, 40);
            btnInvestigate.Enabled = false;
            btnInvestigate.Click += (s, e) => ResolveWithoutPenalty();
            Controls.Add(btnInvestigate);

            btnDismiss.Text = "SANCIONAR";
            btnDismiss.Location = new Point(210, 425);
            btnDismiss.Size = new Size(180, 40);
            btnDismiss.Enabled = false;
            btnDismiss.Visible = true;
            btnDismiss.Click += (s, e) => OpenPenalty();
            Controls.Add(btnDismiss);
            
            Button btnClose = new Button
            {
                Text = "CERRAR",
                Location = new Point(660, 425),
                Size = new Size(120, 40)
            };

            btnClose.Click += (s, e) => Close();
            Controls.Add(btnClose);

            ApplyF1Theme(btnClose);

            cmbRaces.SelectedIndexChanged += (s, e) => LoadEvents();
            lstEvents.SelectedIndexChanged += (s, e) => ShowDetails();

            Load += (s, e) =>
            {
                try
                {
                    cmbRaces.DataSource = service.GetAllRaces()
                        .OrderBy(r => r.Date)
                        .ToList();

                    cmbRaces.SelectedIndex = -1;
                    LoadEvents();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            };
        }

        private void ApplyF1Theme(Button btnClose)
        {
            Color background = Color.FromArgb(18, 18, 22);
            Color input = Color.FromArgb(45, 45, 50);
            Color red = Color.FromArgb(225, 6, 0);

            ClientSize = new Size(840, 560);
            BackColor = background;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            MinimizeBox = false;

            // Etiquetas existentes.
            foreach (Control control in Controls)
            {
                if (control is Label label)
                {
                    label.ForeColor = Color.White;
                    label.Font = new Font(
                        "Segoe UI", 10F, FontStyle.Bold);

                    if (label.Text == "Carrera")
                        label.Location = new Point(20, 80);
                    else
                        label.Location = new Point(20, 118);
                }
            }

            // Cabecera.
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 54,
                BackColor = red
            };

            header.Controls.Add(new Label
            {
                Text = "INVESTIGAR EVENTO",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            });

            Controls.Add(header);

            // Selector de carrera.
            cmbRaces.Location = new Point(100, 76);
            cmbRaces.Size = new Size(720, 28);
            cmbRaces.BackColor = input;
            cmbRaces.ForeColor = Color.White;
            cmbRaces.FlatStyle = FlatStyle.Flat;

            // Lista de eventos.
            lstEvents.Location = new Point(20, 145);
            lstEvents.Size = new Size(350, 320);
            lstEvents.BackColor = input;
            lstEvents.ForeColor = Color.White;
            lstEvents.BorderStyle = BorderStyle.FixedSingle;
            lstEvents.HorizontalScrollbar = true;

            Controls.Add(new Label
            {
                Text = "Información del evento",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(390, 118)
            });

            // Detalles.
            txtDetails.Location = new Point(390, 145);
            txtDetails.Size = new Size(430, 320);
            txtDetails.BackColor = input;
            txtDetails.ForeColor = Color.White;
            txtDetails.BorderStyle = BorderStyle.FixedSingle;

            // Botones.
            btnInvestigate.Location = new Point(20, 495);
            btnInvestigate.Size = new Size(175, 40);

            btnDismiss.Location = new Point(210, 495);
            btnDismiss.Size = new Size(210, 40);

            btnClose.Location = new Point(700, 495);
            btnClose.Size = new Size(120, 40);

            foreach (Button button in new[]
            {
        btnInvestigate, btnDismiss, btnClose
    })
            {
                button.BackColor = button == btnClose
                    ? Color.FromArgb(75, 75, 80)
                    : red;

                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold);
                button.Cursor = Cursors.Hand;
                button.UseVisualStyleBackColor = false;
            }
        }
        private void LoadEvents()
        {
            try
            {
                lstEvents.DataSource = null;

                if (cmbRaces.SelectedItem is Race race)
                {
                    lstEvents.DataSource =
                       service.getNotedEventNotPunishedFromRace(race).ToList();
                }

                lstEvents.ClearSelected();
                ShowDetails();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowDetails()
        {
            Noted noted = lstEvents.SelectedItem as Noted;

            btnInvestigate.Enabled = noted != null;
            btnDismiss.Enabled = noted != null;
            txtDetails.Clear();

            if (noted == null)
                return;

            string drivers = string.Join(
                ", ",
                noted.InvolvedParticipants.Select(p =>
                    $"{p.Contract.Driver.Code} - {p.Contract.Driver.Name}"));

            txtDetails.Text =
                $"Momento: {noted.TimeStamp:dd/MM/yyyy HH:mm:ss}\r\n" +
                $"Vuelta: {noted.Lap}\r\n" +
                $"Tipo: {noted.IncidentType}\r\n\r\n" +
                $"Descripción: {noted.Description}\r\n\r\n" +
                $"Pilotos: {drivers}";
        }
        private void OpenPenalty()
        {
            try
            {
                Noted noted = lstEvents.SelectedItem as Noted;

                if (noted == null)
                    return;

                using (var form = new FormPenalty(service, noted))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
                        LoadEvents();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }
        private void ResolveWithoutPenalty()
        {
            try
            {
                Noted noted = lstEvents.SelectedItem as Noted;

                if (noted == null)
                    return;

                service.setNotFurtherAction(noted);
                LoadEvents();

                MessageBox.Show(
                    "Evento resuelto sin sanción.",
                    "Investigación de evento",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Revisión de evento",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}