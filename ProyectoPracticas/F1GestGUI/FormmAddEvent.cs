using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public partial class FormAddEvent : Form
    {
        public IF1GestService Service { get; set; }

        private ComboBox cmbRaces;
        private ListBox lstParticipations;
        private DateTimePicker dtpTimestamp;
        private NumericUpDown numLap;
        private ComboBox cmbIncidentType;
        private TextBox txtDescription;
        private Button btnAddEvent;
        private Button btnClose;

        public FormAddEvent()
        {
            InitializeComponent();
            BuildF1Interface();
            WireEvents();
        }

        private void BuildF1Interface()
        {
            this.Text = "AÑADIR EVENTO EN CARRERA (CU4)";
            this.ClientSize = new Size(780, 520);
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
                Text = "AÑADIR EVENTO EN CARRERA",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(24, 12)
            };
            pnlHeader.Controls.Add(lblTitle);
            this.Controls.Add(pnlHeader);

            // Tarjeta central oscura
            Panel pnlCard = new Panel
            {
                BackColor = Color.FromArgb(32, 28, 32),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(30, 72),
                Size = new Size(720, 372)
            };
            this.Controls.Add(pnlCard);

            AddLabel(pnlCard, "Carrera", 22, 20);
            AddLabel(pnlCard, "Pilotos involucrados (uno o varios)", 22, 64);
            AddLabel(pnlCard, "Momento", 385, 64);
            AddLabel(pnlCard, "Vuelta", 385, 126);
            AddLabel(pnlCard, "Tipo de evento", 515, 126);
            AddLabel(pnlCard, "Descripción", 385, 188);

            cmbRaces = new ComboBox
            {
                Location = new Point(110, 16),
                Size = new Size(588, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FormattingEnabled = true
            };
            StyleInput(cmbRaces);
            cmbRaces.Format += (s, ev) =>
            {
                if (ev.ListItem is Race r)
                {
                    string circuitName = r.Circuit != null ? r.Circuit.Name : "Carrera";
                    ev.Value = $"{circuitName} ({r.Date:dd/MM/yyyy})";
                }
            };
            pnlCard.Controls.Add(cmbRaces);

            lstParticipations = new ListBox
            {
                Location = new Point(22, 88),
                Size = new Size(340, 260),
                SelectionMode = SelectionMode.MultiExtended,
                FormattingEnabled = true
            };
            StyleInput(lstParticipations);
            lstParticipations.Format += (s, ev) =>
            {
                if (ev.ListItem is Participation p)
                {
                    string driverName = p.Contract?.Driver?.Name ?? "Piloto";
                    string teamName = p.Contract?.Team?.Name ?? "Equipo";
                    ev.Value = $"{driverName} - {teamName}";
                }
            };
            pnlCard.Controls.Add(lstParticipations);

            dtpTimestamp = new DateTimePicker
            {
                Location = new Point(385, 88),
                Size = new Size(313, 26),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy HH:mm",
                Font = new Font("Segoe UI", 9.5F)
            };
            pnlCard.Controls.Add(dtpTimestamp);

            numLap = new NumericUpDown
            {
                Location = new Point(385, 150),
                Size = new Size(110, 26),
                Minimum = 0,
                Maximum = 200,
                Value = 0
            };
            StyleInput(numLap);
            pnlCard.Controls.Add(numLap);

            cmbIncidentType = new ComboBox
            {
                Location = new Point(515, 150),
                Size = new Size(183, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            StyleInput(cmbIncidentType);
            pnlCard.Controls.Add(cmbIncidentType);

            txtDescription = new TextBox
            {
                Location = new Point(385, 212),
                Size = new Size(313, 136),
                Multiline = true
            };
            StyleInput(txtDescription);
            pnlCard.Controls.Add(txtDescription);

            btnAddEvent = new Button
            {
                Text = "REGISTRAR EVENTO",
                Location = new Point(380, 458),
                Size = new Size(210, 38)
            };
            StyleButton(btnAddEvent, Color.FromArgb(225, 6, 0));
            this.Controls.Add(btnAddEvent);
            btnAddEvent.BringToFront();

            btnClose = new Button
            {
                Text = "CERRAR",
                Location = new Point(604, 458),
                Size = new Size(146, 38)
            };
            StyleButton(btnClose, Color.FromArgb(75, 75, 80));
            this.Controls.Add(btnClose);
            btnClose.BringToFront();
        }

        private void WireEvents()
        {
            this.Load += FormAddEvent_Load;
            cmbRaces.SelectedIndexChanged += cmbRaces_SelectedIndexChanged;
            btnAddEvent.Click += btnAddEvent_Click;
            btnClose.Click += btnClose_Click;
        }

        private void FormAddEvent_Load(object sender, EventArgs e)
        {
            dtpTimestamp.Value = DateTime.Now;
            numLap.Value = 0;

            cmbIncidentType.DataSource = Enum.GetValues(typeof(IncidentType));
            cmbIncidentType.SelectedItem = IncidentType.None;

            if (Service != null)
            {
                var races = Service.GetAllRaces().ToList();
                cmbRaces.DataSource = races;
                if (races.Any())
                {
                    cmbRaces.SelectedIndex = 0;
                    LoadParticipationsForSelectedRace();
                }
            }
        }

        private void cmbRaces_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadParticipationsForSelectedRace();
        }

        private void LoadParticipationsForSelectedRace()
        {
            Race selectedRace = cmbRaces.SelectedItem as Race;
            if (selectedRace == null || Service == null)
            {
                lstParticipations.DataSource = null;
                return;
            }

            var participations = Service.GetParticipations(selectedRace).ToList();
            lstParticipations.BeginUpdate();
            lstParticipations.DataSource = null;
            lstParticipations.DataSource = participations;
            lstParticipations.ClearSelected();
            lstParticipations.EndUpdate();
            lstParticipations.Refresh();
        }

        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            try
            {
                if (Service == null)
                    return;

                Race selectedRace = cmbRaces.SelectedItem as Race;
                string description = txtDescription.Text.Trim();
                int lap = (int)numLap.Value;
                DateTime timeStamp = dtpTimestamp.Value;
                IncidentType incidentType = cmbIncidentType.SelectedItem is IncidentType it
                    ? it
                    : IncidentType.None;

                List<Participation> selectedParticipants = lstParticipations.SelectedItems
                    .Cast<Participation>()
                    .ToList();

                Service.AddEvent(description, lap, timeStamp, selectedRace, incidentType, selectedParticipants);

                string tipoTexto = incidentType == IncidentType.None
                    ? "Evento registrado correctamente."
                    : $"Evento anotado ({incidentType}) registrado correctamente.";

                MessageBox.Show(tipoTexto, "CU4 - Evento", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtDescription.Clear();
                numLap.Value = 0;
                dtpTimestamp.Value = DateTime.Now;
                cmbIncidentType.SelectedItem = IncidentType.None;
                lstParticipations.ClearSelected();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el evento: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(x, y)
            });
        }

        private void StyleInput(Control ctrl)
        {
            ctrl.BackColor = Color.FromArgb(45, 45, 50);
            ctrl.ForeColor = Color.White;
            ctrl.Font = new Font("Segoe UI", 9.5F);
            if (ctrl is ComboBox cb)
                cb.FlatStyle = FlatStyle.Flat;
            else if (ctrl is ListBox lb)
                lb.BorderStyle = BorderStyle.FixedSingle;
            else if (ctrl is TextBox tb)
                tb.BorderStyle = BorderStyle.FixedSingle;
        }

        private void StyleButton(Button btn, Color backColor)
        {
            btn.BackColor = backColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }
    }
}