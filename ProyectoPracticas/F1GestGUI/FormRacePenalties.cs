using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using F1Gest.Entities;
using F1Gest.Services;

namespace F1GestGUI
{
    public class FormRacePenalties : Form
    {
        private readonly IF1GestService service;
        private readonly ComboBox cmbRaces = new ComboBox();
        private readonly DataGridView grid = new DataGridView();

        public FormRacePenalties(IF1GestService service)
        {
            this.service = service
                ?? throw new ArgumentNullException(nameof(service));

            Text = "SANCIONES EN CARRERA (CU8)";
            ClientSize = new Size(1100, 580);
            MinimumSize = new Size(900, 450);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(18, 18, 22);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10F);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 54F));
            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60F));
            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 60F));

            Controls.Add(layout);

            Label title = new Label
            {
                Text = "PILOTOS SANCIONADOS EN CARRERA",
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = new Padding(20, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(225, 6, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };

            layout.Controls.Add(title, 0, 0);

            TableLayoutPanel selection = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(16, 10, 16, 10)
            };

            selection.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 90F));
            selection.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            selection.Controls.Add(new Label
            {
                Text = "Carrera",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            cmbRaces.Dock = DockStyle.Fill;
            cmbRaces.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRaces.BackColor = Color.FromArgb(45, 45, 50);
            cmbRaces.ForeColor = Color.White;
            cmbRaces.FlatStyle = FlatStyle.Flat;
            cmbRaces.FormattingEnabled = true;

            cmbRaces.Format += (s, e) =>
            {
                if (e.ListItem is Race race)
                    e.Value =
                        $"{race.Circuit?.Name} ({race.Date:dd/MM/yyyy})";
            };

            selection.Controls.Add(cmbRaces, 1, 0);
            layout.Controls.Add(selection, 0, 1);

            grid.Dock = DockStyle.Fill;
            grid.Margin = new Padding(16, 0, 16, 0);
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoGenerateColumns = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.FromArgb(32, 28, 32);
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.WrapMode =
            DataGridViewTriState.True;

            grid.ColumnHeadersHeightSizeMode =
            DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(225, 6, 0);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            grid.DefaultCellStyle.BackColor =
                Color.FromArgb(45, 45, 50);
            grid.DefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(140, 4, 0);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;

            AddColumn("Vuelta", "Vuelta", 45);
            AddColumn("Instante", "Instante", 140);
            AddColumn("CodigoPiloto", "Código piloto", 75);
            AddColumn("Descripcion", "Descripción", 220);
            AddColumn("Aplicacion", "Aplicación", 80);
            AddColumn("Tipo", "Sanción", 100);

            grid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "CumplidaEnCarrera",
                HeaderText = "Cumplida en carrera",
                FillWeight = 85,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });

            grid.Columns[1].DefaultCellStyle.Format =
                "dd/MM/yyyy HH:mm:ss";

            layout.Controls.Add(grid, 0, 2);

            Panel footer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 8, 16, 8)
            };

            Button btnClose = new Button
            {
                Text = "CERRAR",
                Dock = DockStyle.Right,
                Width = 140,
                BackColor = Color.FromArgb(75, 75, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();

            footer.Controls.Add(btnClose);
            layout.Controls.Add(footer, 0, 3);

            cmbRaces.SelectedIndexChanged +=
                (s, e) => LoadPenalties();

            Load += (s, e) =>
            {
                try
                {
                    cmbRaces.DataSource = service.GetAllRaces()
                        .OrderBy(r => r.Date)
                        .ToList();

                    cmbRaces.SelectedIndex = -1;
                    LoadPenalties();
                }
                catch (Exception ex)
                {
                    ShowError(ex);
                }
            };
        }

        private void AddColumn(
            string property, string title, float weight)
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = property,
                HeaderText = title,
                FillWeight = weight,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        }

        private void LoadPenalties()
        {
            try
            {
                grid.DataSource = null;

                if (!(cmbRaces.SelectedItem is Race race))
                    return;

                grid.DataSource = service.getPenaltiesFromRace(race)
                    .OrderBy(p => p.NotedEvent.TimeStamp)
                    .Select(p => new
                    {
                        Vuelta = p.NotedEvent.Lap,
                        Instante = p.NotedEvent.TimeStamp,
                        CodigoPiloto = p.Participation.Contract.Driver.Code,
                        Descripcion = p.NotedEvent.Description,
                        Aplicacion = p.Application.ToString(),
                        Tipo = p.Type.ToString(),
                        CumplidaEnCarrera = p.ServedDuringRace
                    })
                    .ToList();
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
                "Sanciones en carrera",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}