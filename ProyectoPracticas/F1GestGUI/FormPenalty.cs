using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public class FormPenalty : Form
    {
        private readonly IF1GestService service;
        private readonly Noted notedEvent;

        private readonly ComboBox cmbParticipants = new ComboBox();
        private readonly ComboBox cmbTypes = new ComboBox();
        private readonly ComboBox cmbApplications = new ComboBox();

        public FormPenalty(IF1GestService service, Noted notedEvent)
        {
            this.service = service
                ?? throw new ArgumentNullException(nameof(service));

            this.notedEvent = notedEvent
                ?? throw new ArgumentNullException(nameof(notedEvent));

            Text = "SANCIONAR EVENTO (CU7)";
            ClientSize = new Size(760, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(18, 18, 22);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 54,
                BackColor = Color.FromArgb(225, 6, 0)
            };

            header.Controls.Add(new Label
            {
                Text = "SANCIONAR EVENTO",
                Location = new Point(20, 14),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            });

            Controls.Add(header);

            TextBox details = new TextBox
            {
                Location = new Point(20, 75),
                Size = new Size(720, 70),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.FromArgb(45, 45, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Text =
                    $"Carrera: {notedEvent.Race.Circuit.Name} " +
                    $"({notedEvent.Race.Date:dd/MM/yyyy})\r\n" +
                    $"Vuelta: {notedEvent.Lap} — " +
                    $"{notedEvent.TimeStamp:dd/MM/yyyy HH:mm:ss}\r\n" +
                    notedEvent.Description
            };

            Controls.Add(details);

            AddField("Piloto involucrado", cmbParticipants, 175);
            AddField("Tipo de sanción", cmbTypes, 235);
            AddField("Aplicación", cmbApplications, 295);

            cmbParticipants.FormattingEnabled = true;
            cmbParticipants.Format += (s, e) =>
            {
                if (e.ListItem is Participation participation)
                {
                    e.Value =
                        $"{participation.Contract.Driver.Code} — " +
                        $"{participation.Contract.Driver.Name} — " +
                        participation.Contract.Team.Name;
                }
            };

            Button btnSave = new Button
            {
                Text = "GUARDAR SANCIÓN",
                Location = new Point(330, 370),
                Size = new Size(230, 42),
                BackColor = Color.FromArgb(225, 6, 0)
            };

            Button btnCancel = new Button
            {
                Text = "CANCELAR",
                Location = new Point(580, 370),
                Size = new Size(160, 42),
                BackColor = Color.FromArgb(75, 75, 80)
            };

            foreach (Button button in new[] { btnSave, btnCancel })
            {
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold);
                button.Cursor = Cursors.Hand;
                button.UseVisualStyleBackColor = false;
                Controls.Add(button);
            }

            btnSave.Click += SavePenalty;
            btnCancel.Click += (s, e) => Close();

            Load += (s, e) =>
            {
                try
                {
                    cmbParticipants.DataSource =
                        service.getInvolvedParticipationsInvestigated(
                            notedEvent).ToList();

                    cmbTypes.DataSource =
                        Enum.GetValues(typeof(PenaltyType))
                            .Cast<PenaltyType>()
                            .Where(t => t != PenaltyType.NoFurtherAction)
                            .ToList();

                    cmbApplications.DataSource =
                        Enum.GetValues(typeof(PenaltyApplication))
                            .Cast<PenaltyApplication>()
                            .Where(a => a != PenaltyApplication.None)
                            .ToList();

                    cmbParticipants.SelectedIndex = -1;
                    cmbTypes.SelectedIndex = -1;
                    cmbApplications.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                    Close();
                }
            };
        }

        private void AddField(
            string text, ComboBox combo, int top)
        {
            Controls.Add(new Label
            {
                Text = text,
                Location = new Point(20, top + 4),
                AutoSize = true,
                Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold)
            });

            combo.Location = new Point(200, top);
            combo.Size = new Size(540, 28);
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.BackColor = Color.FromArgb(45, 45, 50);
            combo.ForeColor = Color.White;
            combo.FlatStyle = FlatStyle.Flat;

            Controls.Add(combo);
        }

        private void SavePenalty(object sender, EventArgs e)
        {
            try
            {
                if (cmbParticipants.SelectedItem == null ||
                    cmbTypes.SelectedItem == null ||
                    cmbApplications.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Selecciona un piloto, un tipo de sanción " +
                        "y su aplicación.",
                        "Datos incompletos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                service.setPenalty(
                    notedEvent,
                    (PenaltyApplication)cmbApplications.SelectedItem,
                    (PenaltyType)cmbTypes.SelectedItem,
                    (Participation)cmbParticipants.SelectedItem);

                MessageBox.Show(
                    "Sanción guardada correctamente.",
                    "Sancionar evento",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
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
                "Sancionar evento",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
